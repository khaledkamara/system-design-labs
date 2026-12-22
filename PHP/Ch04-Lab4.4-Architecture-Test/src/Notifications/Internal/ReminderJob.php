<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Notifications\Internal;

use ClinicHub\Modules\Patients\Internal\PatientsDbContext;

/** Sends tomorrow's reminders. Finds the patient's phone number. */
final class ReminderJob
{
    public function __construct(private PatientsDbContext $patients)
    {
    }

    public function phoneOf(int $patientId): ?string
    {
        return $this->patients->phones[$patientId] ?? null;
    }
}
