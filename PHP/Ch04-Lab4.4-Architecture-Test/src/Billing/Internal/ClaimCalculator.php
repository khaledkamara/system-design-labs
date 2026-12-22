<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Billing\Internal;

use ClinicHub\Modules\Scheduling\Internal\VisitLengthRules;

/** Prices a claim. Needs to know how long the visit was. */
final class ClaimCalculator
{
    public function __construct(private VisitLengthRules $visitLength)
    {
    }

    public function priceFor(string $appointmentId, float $pricePerHour): float
    {
        return $pricePerHour * $this->visitLength->minutesFor($appointmentId) / 60;
    }
}
