<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Messaging;

/** The event the Ordering service publishes. */
final class OrderPlaced
{
    public function __construct(public readonly string $orderId, public readonly string $customerId, public readonly float $total)
    {
    }
}
