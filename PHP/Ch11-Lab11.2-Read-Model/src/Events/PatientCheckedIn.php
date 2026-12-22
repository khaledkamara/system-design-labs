<?php

declare(strict_types=1);

namespace ClinicHub\Reporting\Events;

final class PatientCheckedIn extends IntegrationEvent
{
    public function __construct(string $eventId, int $offset, int $clinicId,
                                public readonly string $appointmentId, public readonly \DateTimeImmutable $at)
    {
        parent::__construct($eventId, $offset, $clinicId);
    }
}
