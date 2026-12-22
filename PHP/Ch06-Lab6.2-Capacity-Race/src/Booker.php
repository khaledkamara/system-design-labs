<?php

declare(strict_types=1);

namespace ClinicHub\CapacityRace;

interface Booker
{
    /** Takes one place in the session. Returns false when the session is full. */
    public function tryTakePlace(int $sessionId): bool;
}
