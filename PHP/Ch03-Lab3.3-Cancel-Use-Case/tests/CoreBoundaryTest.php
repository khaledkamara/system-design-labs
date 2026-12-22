<?php

declare(strict_types=1);

namespace ClinicHub\Cancel\Tests;

use PHPUnit\Framework\TestCase;

/** The lab's rule for the core, as a test: it must not use PDO, HTTP calls or the web classes. */
final class CoreBoundaryTest extends TestCase
{
    private const FORBIDDEN = ['PDO', 'file_get_contents', 'curl_', 'stream_context_create', 'fsockopen',
                               'ClinicHub\\Cancel\\Request', 'ClinicHub\\Cancel\\Response', 'OldBookingsController'];

    public function testTheCoreUsesNoSqlHttpOrWebCode(): void
    {
        $bad = [];
        foreach (glob(__DIR__ . '/../src/Core/*.php') ?: [] as $file) {
            $code = (string) file_get_contents($file);
            foreach (self::FORBIDDEN as $word) {
                if (str_contains($code, $word)) {
                    $bad[] = basename($file) . ": $word";
                }
            }
        }
        self::assertSame([], $bad, 'The core uses: ' . implode(', ', $bad));
    }
}
