<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Loyalty;

use ClinicHub\Outbox\Messaging\Message;

/**
 * Part B: one point for every full 10 of the order total. The broker delivers at least once, so the same message can
 * arrive more than once; a repeat must add no points.
 */
final class OrderPlacedHandler
{
    public function __construct(private LoyaltyDb $db)
    {
    }

    public function handle(Message $message): void
    {
        throw new \LogicException('Lab 10.2 Part B: write the inbox handler');
    }
}
