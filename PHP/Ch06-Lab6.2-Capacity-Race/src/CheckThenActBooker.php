<?php

declare(strict_types=1);

namespace ClinicHub\CapacityRace;

/**
 * The pattern that breaks: read the capacity, decide, then write. The pause stands in for everything that happens
 * between the two steps in real code (validation, an insurance check, a slow network).
 */
final class CheckThenActBooker implements Booker
{
    public function __construct(private SessionStore $store, private int $pauseMs)
    {
    }

    public function tryTakePlace(int $sessionId): bool
    {
        $pdo = $this->store->open();
        $q = $pdo->prepare('SELECT Capacity, Booked FROM Sessions WHERE Id = ?');
        $q->execute([$sessionId]);
        [$capacity, $booked] = $q->fetch(\PDO::FETCH_NUM);
        $q->closeCursor();
        if ($booked >= $capacity) {
            return false;
        }
        usleep($this->pauseMs * 1000);
        $pdo->prepare('UPDATE Sessions SET Booked = Booked + 1 WHERE Id = ?')->execute([$sessionId]);
        return true;
    }
}
