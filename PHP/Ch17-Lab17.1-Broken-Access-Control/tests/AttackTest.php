<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling\Tests;

use ClinicHub\Scheduling\App;
use ClinicHub\Scheduling\Response;
use ClinicHub\Scheduling\Router;
use PHPUnit\Framework\TestCase;

/**
 * Each test signs in as someone and tries what an attacker would. At the start five fail, one for each open endpoint,
 * and the endpoint 6 test passes. "Denied" means 403 or 404; 404 is the better answer for another tenant's data,
 * because it reveals nothing.
 */
final class AttackTest extends TestCase
{
    private Router $app;

    protected function setUp(): void
    {
        $this->app = App::make();
    }

    private function as(string $user, int $tenant, string $role, string $method, string $url): Response
    {
        return $this->app->handle($method, $url, ['authorization' => "Demo $user;$tenant;$role"]);
    }

    // Rahma's receptionist works in tenant 2. Nile Care is tenant 1.
    private function rahmaReceptionist(string $method, string $url): Response
    {
        return $this->as('rh_reception', 2, 'Receptionist', $method, $url);
    }

    private static function assertDenied(Response $r): void
    {
        self::assertContains($r->status, [403, 404], "Expected 403 or 404, got {$r->status}: " . json_encode($r->body));
    }

    public function testEndpoint1AnotherTenantsClinicIsNotListed(): void
    {
        self::assertDenied($this->rahmaReceptionist('GET', '/appointments?clinicId=12'));
    }

    public function testEndpoint2AnotherTenantsPatientIsNotShown(): void
    {
        self::assertDenied($this->rahmaReceptionist('GET', '/patients/501'));
    }

    public function testEndpoint3CountingDownExportIdsFindsNothingThatIsNotYours(): void
    {
        // Rahma's manager owns export 2. Exports 1 and 3 belong to Nile Care.
        self::assertSame(200, $this->as('rh_manager', 2, 'Manager', 'GET', '/exports/2/file')->status);
        self::assertDenied($this->as('rh_manager', 2, 'Manager', 'GET', '/exports/1/file'));
    }

    public function testEndpoint4AUserWhoMayNotCancelCannotCancelByCallingTheApi(): void
    {
        self::assertDenied($this->as('pt_mariam', 1, 'Patient', 'POST', '/appointments/9002/cancel'));
        self::assertDenied($this->rahmaReceptionist('POST', '/appointments/9001/cancel'));
    }

    public function testEndpoint5AdminSettingsNeedASignedInAdministrator(): void
    {
        self::assertSame(401, $this->app->handle('GET', '/admin/settings')->status);
        self::assertDenied($this->rahmaReceptionist('GET', '/admin/settings'));
    }

    public function testEndpoint6APatientSeesOnlyHerOwnAppointments(): void
    {
        $body = json_encode($this->as('pt_nour', 2, 'Patient', 'GET', '/me/appointments')->body);
        self::assertStringContainsString('9101', $body);
        self::assertStringNotContainsString('9001', $body);
    }
}
