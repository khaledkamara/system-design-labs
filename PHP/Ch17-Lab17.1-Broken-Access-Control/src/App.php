<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling;

/** The six endpoints from workbook Lab 17.1, numbered as in the lab. Every one validates the token. */
final class App
{
    public static function make(?Store $store = null): Router
    {
        $store ??= new Store();
        $app = new Router(signInRequiredByDefault: false);   // step 3 is about this line
        $find = static fn (array $rows, int $id) => array_values(array_filter($rows, static fn ($r) => $r['id'] === $id))[0] ?? null;

        // 1. Returns the appointments of a clinic.
        $app->add('GET', '/appointments', static fn (Request $r) => new Response(200, array_values(array_filter(
            $store->appointments, static fn ($a) => $a['clinicId'] === (int) ($r->query['clinicId'] ?? 0)))), authorize: true);

        // 2. Returns a patient's profile. Checks the role.
        $app->add('GET', '/patients/{id}', static function (Request $r) use ($store, $find) {
            $p = $find($store->patients, (int) $r->params['id']);
            return $p ? new Response(200, $p) : new Response(404, ['title' => 'Not Found']);
        }, roles: ['Receptionist', 'Doctor']);

        // 3. Returns a finished report file. Export ids are sequential.
        $app->add('GET', '/exports/{id}/file', static function (Request $r) use ($store, $find) {
            $e = $find($store->exports, (int) $r->params['id']);
            return $e ? new Response(200, $e['content'], 'text/csv') : new Response(404, ['title' => 'Not Found']);
        }, authorize: true);

        // 4. Cancels an appointment. The front end hides the button from users who may not cancel.
        $app->add('POST', '/appointments/{id}/cancel', static function (Request $r) use ($store) {
            foreach ($store->appointments as &$a) {
                if ($a['id'] === (int) $r->params['id']) {
                    $a['status'] = 'Cancelled';
                    return new Response(200, ['id' => $a['id'], 'status' => $a['status']]);
                }
            }
            return new Response(404, ['title' => 'Not Found']);
        }, authorize: true);

        // 5. The developer forgot the authorisation attribute.
        $app->add('GET', '/admin/settings', static fn () => new Response(200, $store->adminSettings));

        // 6. The signed-in patient's own appointments, using the user id in the token.
        $app->add('GET', '/me/appointments', static function (Request $r) use ($store) {
            $me = array_values(array_filter($store->patients,
                static fn ($p) => $p['userId'] === $r->user->id && $p['tenantId'] === $r->user->tenantId))[0] ?? null;
            return new Response(200, $me ? array_values(array_filter($store->appointments, static fn ($a) => $a['patientId'] === $me['id'])) : []);
        }, authorize: true);

        return $app;
    }
}
