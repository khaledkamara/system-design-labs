<?php

declare(strict_types=1);

namespace ClinicHub\Reporting\Tests;

use ClinicHub\Reporting\ClinicDayProjection;
use ClinicHub\Reporting\Events\AppointmentBooked;
use ClinicHub\Reporting\Events\AppointmentCancelled;
use ClinicHub\Reporting\Events\ChargeCreated;
use ClinicHub\Reporting\Events\ChargeRefunded;
use PHPUnit\Framework\TestCase;

/** These fail until the read model is built. */
final class ClinicDayProjectionTest extends TestCase
{
    private const DAY = '2026-12-23';
    private string $path;
    private ClinicDayProjection $projection;
    private int $offset = 0;

    protected function setUp(): void
    {
        $this->path = tempnam(sys_get_temp_dir(), 'reporting');
        $this->projection = new ClinicDayProjection($this->path);
        $this->projection->createTables();
    }

    protected function tearDown(): void
    {
        @unlink($this->path);
    }

    private static function tenThirty(): \DateTimeImmutable
    {
        return new \DateTimeImmutable('2026-12-23T10:30:00+02:00');   // Cairo
    }

    private function next(): int
    {
        return ++$this->offset;
    }

    private static function id(): string
    {
        return bin2hex(random_bytes(8));
    }

    public function testABookingThenACancellationCountsOneOfEach(): void
    {
        $appointment = self::id();
        $this->projection->handle(new AppointmentBooked(self::id(), $this->next(), 1, $appointment, self::tenThirty()));
        $this->projection->handle(new AppointmentCancelled(self::id(), $this->next(), 1, $appointment, self::tenThirty(), self::tenThirty()->modify('-5 hours')));
        $row = $this->projection->get(1, self::DAY);
        self::assertSame([1, 1], [$row->booked, $row->cancelled]);
    }

    public function testACancellationReceivedTwiceCountsOnce(): void
    {
        $appointment = self::id();
        $cancelled = new AppointmentCancelled(self::id(), $this->next(), 1, $appointment, self::tenThirty(), self::tenThirty()->modify('-5 hours'));
        $this->projection->handle(new AppointmentBooked(self::id(), $this->next(), 1, $appointment, self::tenThirty()));
        $this->projection->handle($cancelled);
        $this->projection->handle($cancelled);
        self::assertSame(1, $this->projection->get(1, self::DAY)->cancelled);
    }

    public function testRevenueIsChargesMinusRefunds(): void
    {
        $this->projection->handle(new ChargeCreated(self::id(), $this->next(), 1, self::id(), 500, self::tenThirty()));
        $charge = self::id();
        $this->projection->handle(new ChargeCreated(self::id(), $this->next(), 1, $charge, 300, self::tenThirty()));
        $this->projection->handle(new ChargeRefunded(self::id(), $this->next(), 1, $charge, 300, self::tenThirty()->modify('+1 hour')));
        self::assertEqualsWithDelta(500.0, $this->projection->get(1, self::DAY)->revenue, 0.001);
    }

    public function testClinicsAndDaysAreKeptApart(): void
    {
        $this->projection->handle(new AppointmentBooked(self::id(), $this->next(), 1, self::id(), self::tenThirty()));
        $this->projection->handle(new AppointmentBooked(self::id(), $this->next(), 2, self::id(), self::tenThirty()));
        $this->projection->handle(new AppointmentBooked(self::id(), $this->next(), 1, self::id(), self::tenThirty()->modify('+1 day')));
        self::assertSame(1, $this->projection->get(1, self::DAY)->booked);
        self::assertSame(1, $this->projection->get(2, self::DAY)->booked);
        self::assertSame(0, $this->projection->get(3, self::DAY)->booked);
    }
}
