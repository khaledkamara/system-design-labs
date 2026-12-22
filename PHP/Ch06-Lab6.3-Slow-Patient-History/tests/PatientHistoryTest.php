<?php

declare(strict_types=1);

namespace ClinicHub\History\Tests;

use ClinicHub\History\Db;
use ClinicHub\History\HistoryRow;
use ClinicHub\History\PatientHistoryPage;
use ClinicHub\History\SeedData;
use PHPUnit\Framework\TestCase;

final class PatientHistoryTest extends TestCase
{
    private static string $path;

    public static function setUpBeforeClass(): void
    {
        self::$path = tempnam(sys_get_temp_dir(), 'history');
        SeedData::create(self::$path, new \DateTimeImmutable('today'));
    }

    public static function tearDownAfterClass(): void
    {
        @unlink(self::$path);
    }

    /** @return array{list<HistoryRow>, Db} */
    private function load(): array
    {
        $db = new Db(self::$path);
        return [(new PatientHistoryPage($db))->load(SeedData::SLOW_PATIENT), $db];
    }

    // Passes now. Must still pass after your rewrite: the page shows the same thing, only faster.
    public function testThePageShowsTheLastTwoYearsNewestFirstWithNamesAndCodes(): void
    {
        [$rows] = $this->load();
        self::assertCount(120, $rows);
        $dates = array_map(static fn ($r) => $r->serviceDate, $rows);
        $sorted = $dates;
        rsort($sorted);
        self::assertSame($sorted, $dates);
        foreach ($rows as $r) {
            self::assertStringStartsWith('Dr. ', $r->clinician);
            self::assertNotEmpty($r->procedureCodes);
        }
        self::assertSame(240, array_sum(array_map(static fn ($r) => count($r->procedureCodes), $rows)));
    }

    // Fails now. Step 3: one projection, so a handful of statements instead of two per visit.
    public function testThePageSendsAtMostTwoSqlStatements(): void
    {
        [, $db] = $this->load();
        self::assertLessThanOrEqual(2, count($db->statements), 'The page sent ' . count($db->statements) . ' SQL statements.');
    }

    // Fails now. Step 3: a condition the index can use, with no function wrapped around the column.
    public function testTheDateConditionIsSargable(): void
    {
        [, $db] = $this->load();
        foreach ($db->statements as $sql) {
            self::assertStringNotContainsStringIgnoringCase('strftime', $sql);
        }
    }
}
