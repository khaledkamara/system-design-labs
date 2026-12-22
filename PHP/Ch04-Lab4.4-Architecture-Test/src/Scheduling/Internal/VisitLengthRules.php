<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Scheduling\Internal;

final class VisitLengthRules
{
    public function minutesFor(string $appointmentId): int
    {
        return 30;
    }
}
