<?php

declare(strict_types=1);

namespace ClinicHub\PartnerContracts\Tests;

use ClinicHub\PartnerContracts\StartsAtInUtc;
use ClinicHub\PartnerContracts\VersionPipeline;
use PHPUnit\Framework\TestCase;

/** Part A. The first three fail until StartsAtInUtc is written. */
final class StartsAtInUtcTest extends TestCase
{
    private static function api(): VersionPipeline
    {
        return new VersionPipeline([new StartsAtInUtc()]);
    }

    /** @return array<string, mixed> */
    private static function current(string $startsAt, string $zone): array
    {
        return ['id' => 'apt_9001', 'status' => 'Booked', 'clinicName' => 'Nile Care Smouha', 'startsAt' => $startsAt, 'clinicTimeZone' => $zone];
    }

    public function testAnOldPartnerGetsLocalClinicTimeWithoutAnOffset(): void
    {
        $old = self::api()->forPartner(self::current('2026-12-23T08:30:00+00:00', 'Africa/Cairo'), '2026-11-01');
        self::assertSame('2026-12-23T10:30:00', $old['startTime'] ?? null);
        self::assertArrayNotHasKey('startsAt', $old);
    }

    public function testEachClinicUsesItsOwnTimeZone(): void
    {
        $old = self::api()->forPartner(self::current('2026-12-23T08:30:00+00:00', 'Asia/Riyadh'), '2026-11-01');
        self::assertSame('2026-12-23T11:30:00', $old['startTime'] ?? null);
    }

    public function testOtherFieldsAreLeftAlone(): void
    {
        $old = self::api()->forPartner(self::current('2026-12-23T08:30:00+00:00', 'Africa/Cairo'), '2026-11-01');
        self::assertSame(['apt_9001', 'Booked', 'Nile Care Smouha'], [$old['id'], $old['status'], $old['clinicName']]);
    }

    public function testAPartnerOnTheCurrentVersionGetsTheCurrentShape(): void
    {
        $now = self::api()->forPartner(self::current('2026-12-23T08:30:00+00:00', 'Africa/Cairo'), '2026-12-01');
        self::assertSame('2026-12-23T08:30:00+00:00', $now['startsAt']);
    }
}
