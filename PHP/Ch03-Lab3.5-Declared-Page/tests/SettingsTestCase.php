<?php

declare(strict_types=1);

namespace ClinicHub\Settings\Tests;

use ClinicHub\Settings\App;
use PHPUnit\Framework\TestCase;

abstract class SettingsTestCase extends TestCase
{
    private App $app;
    private string $db;

    protected function setUp(): void
    {
        $this->db = tempnam(sys_get_temp_dir(), 'settings');
        $this->app = App::make($this->db);
    }

    protected function tearDown(): void
    {
        @unlink($this->db);
    }

    /** @return array{0: int, 1: mixed} */
    protected function as(string $role, string $method, string $url, mixed $body = null, int $chain = 1): array
    {
        return $this->app->handle($method, $url, $body, ['x-role' => $role, 'x-chain' => (string) $chain]);
    }
}
