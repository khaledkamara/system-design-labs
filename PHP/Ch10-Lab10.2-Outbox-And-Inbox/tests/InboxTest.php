<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Tests;

use ClinicHub\Outbox\Loyalty\LoyaltyDb;
use ClinicHub\Outbox\Loyalty\OrderPlacedHandler;
use ClinicHub\Outbox\Messaging\Message;
use ClinicHub\Outbox\Messaging\OrderPlaced;
use PHPUnit\Framework\TestCase;

/** Part B. These fail until the handler is written. */
final class InboxTest extends TestCase
{
    private string $path;
    private LoyaltyDb $db;

    protected function setUp(): void
    {
        $this->path = tempnam(sys_get_temp_dir(), 'loyalty');
        $this->db = new LoyaltyDb($this->path);
    }

    protected function tearDown(): void
    {
        @unlink($this->path);
    }

    private static function placed(string $customer, float $total): Message
    {
        return Message::for(new OrderPlaced(bin2hex(random_bytes(8)), $customer, $total));
    }

    public function testAnOrderAddsOnePointPerFullTen(): void
    {
        (new OrderPlacedHandler($this->db))->handle(self::placed('cust-1', 455));
        self::assertSame(45, $this->db->pointsOf('cust-1'));
    }

    public function testTheSameMessageDeliveredTwiceAddsPointsOnce(): void
    {
        $message = self::placed('cust-2', 300);
        (new OrderPlacedHandler($this->db))->handle($message);
        (new OrderPlacedHandler($this->db))->handle($message);
        self::assertSame(30, $this->db->pointsOf('cust-2'));
    }

    public function testTwoOrdersAddUp(): void
    {
        (new OrderPlacedHandler($this->db))->handle(self::placed('cust-3', 100));
        (new OrderPlacedHandler($this->db))->handle(self::placed('cust-3', 250));
        self::assertSame(35, $this->db->pointsOf('cust-3'));
    }
}
