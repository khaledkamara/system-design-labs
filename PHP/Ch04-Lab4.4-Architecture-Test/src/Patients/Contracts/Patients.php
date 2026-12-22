<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Patients\Contracts;

interface Patients
{
    /** @return array{patientId: int, phone: string, preferredLanguage: string}|null */
    public function contactOf(int $patientId): ?array;
}
