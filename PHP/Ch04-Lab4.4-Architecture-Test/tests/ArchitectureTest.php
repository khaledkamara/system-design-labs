<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Tests;

use PHPUnit\Framework\TestCase;

/**
 * ClinicHub's architecture test from Book Chapter 4. On this pull request it fails with the report the workbook prints
 * in Lab 4.4. Judge each line, fix the real violations, correct the test where it is wrong, and add the test that would
 * have caught October's rounding bug.
 */
final class ArchitectureTest extends TestCase
{
    public function testModulesOnlyDependOnOtherModulesContracts(): void
    {
        $pairs = Dependencies::all();
        $violations = [];
        foreach (Modules::all() as $module) {
            $forbidden = array_map(static fn ($o) => $o['internal'],
                array_filter(Modules::all(), static fn ($o) => $o['name'] !== $module['name']));
            foreach ($pairs as [$source, $target]) {
                if (!str_starts_with($source, $module['namespace'] . '\\')) {
                    continue;
                }
                foreach ($forbidden as $ns) {
                    if (str_starts_with($target, $ns)) {
                        $violations[] = Dependencies::short($source) . ' -> ' . Dependencies::short($target);
                        break;
                    }
                }
            }
        }

        $report = implode("\n", array_map(static fn ($v, $i) => ($i + 1) . ". $v", $violations, array_keys($violations)));
        self::assertSame([], $violations, "Modules_only_depend_on_other_modules_contracts FAILED\n$report");
    }

    // Step 4: add a test here that would have caught the October rounding bug before it happened.
}
