<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Ordering;

use ClinicHub\Outbox\Messaging\FakeBroker;

/** Part A, step 2: publishes what the outbox holds. Returns how many messages it published. */
final class OutboxRelay
{
    public function __construct(private OrderingDb $db, private FakeBroker $bus)
    {
    }

    public function publishPending(): int
    {
        throw new \LogicException('Lab 10.2 Part A: write the relay');
    }
}
