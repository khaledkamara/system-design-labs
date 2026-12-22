<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Scheduling\Contracts;

interface Scheduling
{
    public function book(int $sessionId, int $patientId): string;
}
