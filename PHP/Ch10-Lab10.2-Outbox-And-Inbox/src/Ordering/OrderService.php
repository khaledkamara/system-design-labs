<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Ordering;

use ClinicHub\Outbox\Messaging\FakeBroker;
use ClinicHub\Outbox\Messaging\Message;
use ClinicHub\Outbox\Messaging\OrderPlaced;

/** Part A: placeOrder as the workbook prints it (in C#). Find the problem and rewrite it with an outbox. */
final class OrderService
{
    public function __construct(private OrderingDb $db, private FakeBroker $bus)
    {
    }

    public function placeOrder(string $customerId, float $total): string
    {
        $orderId = bin2hex(random_bytes(16));
        $this->db->open()->prepare('INSERT INTO Orders VALUES (?, ?, ?, ?)')
            ->execute([$orderId, $customerId, $total, gmdate(DATE_ATOM)]);
        $this->bus->publish(Message::for(new OrderPlaced($orderId, $customerId, $total)));
        return $orderId;
    }
}
