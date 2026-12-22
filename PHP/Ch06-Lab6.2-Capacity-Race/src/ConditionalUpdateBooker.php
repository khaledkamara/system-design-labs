<?php

declare(strict_types=1);

namespace ClinicHub\CapacityRace;

/**
 * Your guard: one statement that checks and writes at once, so the database decides who gets the last place.
 * The caller learns the answer from the number of rows the statement changed (PDOStatement::rowCount()).
 */
final class ConditionalUpdateBooker implements Booker
{
    public function __construct(private SessionStore $store)
    {
    }

    public function tryTakePlace(int $sessionId): bool
    {
        throw new \LogicException('Lab 6.2: write the single conditional UPDATE');
    }
}
