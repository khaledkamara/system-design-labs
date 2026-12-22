<?php

declare(strict_types=1);

namespace ClinicHub\Reporting\Events;

/**
 * The integration events the managers' dashboard is built from (Lab 11.2). eventId is unique per event and stays
 * the same if the log delivers it again. offset is the event's position in its partition of the log.
 */
abstract class IntegrationEvent
{
    public function __construct(public readonly string $eventId, public readonly int $offset, public readonly int $clinicId)
    {
    }
}
