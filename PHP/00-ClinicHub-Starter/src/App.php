<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

use Attritect\Http\CrudHttp;
use Attritect\Security\CrudUser;
use Attritect\Security\TenantContext;

/** ClinicHub starter: the running project of the book "System Design", as Chapter 1 finds it. */
final class App
{
    /**
     * DEMO SIGN-IN ONLY. X-Chain picks the clinic chain (1 = Nile Care, 2 = Rahma); every settings page is allowed.
     * A real ClinicHub uses real sign-in; never ship this.
     */
    public static function demoUser(Request $request): CrudUser
    {
        return new CrudUser('demo', [], ['permission' => ['crud:*'], 'tenant' => [$request->header('x-chain', '1')]]);
    }

    public static function make(string $dbPath, ?SmsProvider $sms = null): Router
    {
        Database::createAndSeed($dbPath);
        $engine = Settings::engine($dbPath);
        $bookings = new BookingsController($dbPath, $sms ?? new SmsProvider());

        // /api/crud/... goes to the settings screens.
        $router = new Router(function (Request $r) use ($engine): ?Response {
            if (!str_starts_with($r->path, '/api/crud')) {
                return null;
            }
            $user = self::demoUser($r);
            [$status, $payload] = CrudHttp::handle($engine->session($user, TenantContext::resolve($user, null)),
                $r->method, substr($r->path, strlen('/api/crud')), CrudHttp::parseQuery($r->rawQuery), $r->body);
            // The engine answers with objects that serialise to JSON; turn them into plain arrays.
            return new Response($status, $payload === null ? null : json_decode((string) json_encode($payload), true));
        });

        $timed = static fn (callable $handler) => static function (Request $r) use ($handler): Response {
            $hops = new HopTimer();
            $response = $handler($r, $hops);
            $response->headers['Server-Timing'] = $hops->header();
            error_log(sprintf('%s %s: %s', $r->method, $r->path,
                implode(' | ', array_map(static fn ($h) => sprintf('%s %d ms', $h[0], $h[1]), $hops->hops))));
            return $response;
        };
        $router->add('POST', '/api/bookings', $timed($bookings->book(...)));
        $router->add('POST', '/api/bookings/cancel/{id}', $timed($bookings->cancel(...)));
        $router->add('GET', '/api/bookings', $timed($bookings->list(...)));
        $router->add('GET', '/', static fn () => new Response(200,
            'ClinicHub starter. Try POST /api/bookings {"sessionId":3,"patientId":1} or GET /api/crud/doctors.'));
        return $router;
    }
}
