<?php

declare(strict_types=1);

namespace ClinicHub\Reporting;

/** One row of the managers' dashboard: one clinic, one day (Y-m-d). */
final class ClinicDay
{
    public function __construct(
        public readonly int $clinicId,
        public readonly string $day,
        public readonly int $booked,
        public readonly int $cancelled,
        public readonly int $checkedIn,
        public readonly float $revenue,
    ) {
    }
}
