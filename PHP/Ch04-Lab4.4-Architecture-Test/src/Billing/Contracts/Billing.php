<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Billing\Contracts;

interface Billing
{
    public function totalForVisit(string $visitId): float;
}
