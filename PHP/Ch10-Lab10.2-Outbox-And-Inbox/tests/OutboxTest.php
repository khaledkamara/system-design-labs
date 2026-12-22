<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Tests;

use ClinicHub\Outbox\Messaging\FakeBroker;
use ClinicHub\Outbox\Ordering\OrderingDb;
use ClinicHub\Outbox\Ordering\OrderService;
use ClinicHub\Outbox\Ordering\OutboxRelay;
use PHPUnit\Framework\TestCase;

/** Part A. The first two fail until placeOrder uses an outbox and the relay is written. */
final class OutboxTest extends TestCase
{
    private string $path;
    private OrderingDb $db;

    protected function setUp(): void
    {
        $this->path = tempnam(sys_get_temp_dir(), 'ordering');
        $this->db = new OrderingDb($this->path);
    }

    protected function tearDown(): void
    {
        @unlink($this->path);
    }

    public function testAnOrderPlacedWhileTheBrokerIsDownStillGetsItsEvent(): void
    {
        $broker = new FakeBroker();
        $broker->isDown = true;
        try {
            $orderId = (new OrderService($this->db, $broker))->placeOrder('cust-1', 450);
        } catch (\RuntimeException $e) {
            self::fail('placeOrder failed while the broker was down: ' . $e->getMessage());
        }
        $broker->isDown = false;
        (new OutboxRelay($this->db, $broker))->publishPending();

        $ids = array_map(static fn ($m) => $m->read()['orderId'], array_filter($broker->published, static fn ($m) => $m->type === 'OrderPlaced'));
        self::assertSame([$orderId], array_values($ids));
    }

    public function testTheRelayPublishesEachMessageOnceWhenNothingFails(): void
    {
        $broker = new FakeBroker();
        $orders = new OrderService($this->db, $broker);
        $orders->placeOrder('cust-1', 100);
        $orders->placeOrder('cust-2', 200);
        $relay = new OutboxRelay($this->db, $broker);
        $relay->publishPending();
        $relay->publishPending();
        self::assertCount(2, array_filter($broker->published, static fn ($m) => $m->type === 'OrderPlaced'));
    }

    public function testAnOrderIsAlwaysSaved(): void
    {
        (new OrderService($this->db, new FakeBroker()))->placeOrder('cust-1', 75);
        self::assertSame(1, (int) $this->db->open()->query('SELECT COUNT(*) FROM Orders')->fetchColumn());
    }
}
