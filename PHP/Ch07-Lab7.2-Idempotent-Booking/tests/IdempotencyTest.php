<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi\Tests;

use ClinicHub\PartnerApi\App;
use ClinicHub\PartnerApi\Request;
use ClinicHub\PartnerApi\Router;
use PHPUnit\Framework\TestCase;

/** Part A, made real. The first three fail until POST /bookings honours the Idempotency-Key header. */
final class IdempotencyTest extends TestCase
{
    private Router $app;
    private string $db;

    protected function setUp(): void
    {
        $this->db = tempnam(sys_get_temp_dir(), 'partner');
        $this->app = App::make($this->db);
    }

    protected function tearDown(): void
    {
        @unlink($this->db);
    }

    private function bookingsFor(int $patientId): int
    {
        return count($this->app->handle(new Request('GET', '/bookings', "patientId=$patientId"))->body);
    }

    public function testARetryAfterALostReplyMakesOneBooking(): void
    {
        $response = (new PartnerSoftware($this->app, lostReplies: 2))->book(['patientId' => 101, 'slotId' => 5], 'nile-call-centre-0001');
        self::assertLessThan(300, $response->status);
        self::assertSame(1, $this->bookingsFor(101));
    }

    public function testARepeatGetsTheSameBookingBack(): void
    {
        $partner = new PartnerSoftware($this->app);
        $first = $partner->book(['patientId' => 102, 'slotId' => 6], 'nile-call-centre-0002');
        $again = $partner->book(['patientId' => 102, 'slotId' => 6], 'nile-call-centre-0002');
        self::assertSame($first->body['id'], $again->body['id']);
        self::assertSame(1, $this->bookingsFor(102));
    }

    public function testTheSameKeyWithADifferentBookingIsRefused(): void
    {
        $partner = new PartnerSoftware($this->app);
        self::assertLessThan(300, $partner->book(['patientId' => 103, 'slotId' => 7], 'nile-call-centre-0003')->status);
        $other = $partner->book(['patientId' => 104, 'slotId' => 8], 'nile-call-centre-0003');
        self::assertGreaterThanOrEqual(400, $other->status);   // which 4xx, and what the body says, is your design
        self::assertLessThan(500, $other->status);
        self::assertSame(0, $this->bookingsFor(104));
    }

    public function testDifferentKeysAreDifferentBookings(): void
    {
        $partner = new PartnerSoftware($this->app);
        self::assertSame(201, $partner->book(['patientId' => 105, 'slotId' => 9], 'nile-call-centre-0004')->status);
        $partner->book(['patientId' => 105, 'slotId' => 10], 'nile-call-centre-0005');
        self::assertSame(2, $this->bookingsFor(105));
    }
}
