<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Notifications\Contracts;

interface Notifications
{
    public function sendReminder(string $appointmentId): void;
}
