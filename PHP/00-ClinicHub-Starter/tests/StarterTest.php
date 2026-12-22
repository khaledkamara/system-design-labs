<?php

declare(strict_types=1);

namespace ClinicHub\Starter\Tests;

use ClinicHub\Starter\App;
use ClinicHub\Starter\Request;
use ClinicHub\Starter\Router;
use ClinicHub\Starter\SmsProvider;
use PHPUnit\Framework\TestCase;

/** What the starter promises. These pass from the start; the labs build on them. */
final class StarterTest extends TestCase
{
    private Router $app;
    private string $db;

    protected function setUp(): void
    {
        $this->db = tempnam(sys_get_temp_dir(), 'clinichub');
        $this->app = App::make($this->db, new SmsProvider(1, 2, 0.0));
    }

    protected function tearDown(): void
    {
        @unlink($this->db);
    }

    public function testBookingReturnsTheTimeOfEveryHop(): void
    {
        $response = $this->app->handle(new Request('POST', '/api/bookings', body: ['sessionId' => 3, 'patientId' => 1]));

        self::assertSame(200, $response->status);
        self::assertStringContainsString('db: insert booking', $response->headers['Server-Timing']);
        self::assertStringContainsString('sms: send confirmation', $response->headers['Server-Timing']);
    }

    public function testAFullSessionIsRefused(): void
    {
        $first = $this->app->handle(new Request('POST', '/api/bookings', body: ['sessionId' => 2, 'patientId' => 1]));
        $second = $this->app->handle(new Request('POST', '/api/bookings', body: ['sessionId' => 2, 'patientId' => 2]));

        self::assertSame([200, 409], [$first->status, $second->status]);
    }

    public function testASettingsScreenShowsOnlyTheCallersChain(): void
    {
        $nileCare = $this->app->handle(new Request('GET', '/api/crud/insurance-companies', headers: ['x-chain' => '1']));
        self::assertSame(['Delta Care', 'Misr Health'], array_column($nileCare->body['items'], 'name'));

        // Rahma asks for Nile Care's insurer by id: 404, so the engine doesn't even reveal it exists.
        $other = $this->app->handle(new Request('GET', '/api/crud/insurance-companies/1', headers: ['x-chain' => '2']));
        self::assertSame(404, $other->status);
    }
}
