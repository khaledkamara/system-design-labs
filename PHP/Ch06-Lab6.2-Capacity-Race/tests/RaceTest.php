<?php

declare(strict_types=1);

namespace ClinicHub\CapacityRace\Tests;

use ClinicHub\CapacityRace\Race;
use ClinicHub\CapacityRace\SessionStore;
use PHPUnit\Framework\TestCase;

final class RaceTest extends TestCase
{
    private string $db;
    private SessionStore $store;

    protected function setUp(): void
    {
        $this->db = tempnam(sys_get_temp_dir(), 'race');
        $this->store = new SessionStore($this->db);
    }

    protected function tearDown(): void
    {
        foreach ([$this->db, "{$this->db}-wal", "{$this->db}-shm"] as $f) {
            @unlink($f);
        }
    }

    public function testCheckThenActSellsTheLastPlaceTwice(): void
    {
        $this->store->reset(10, 1);
        $results = Race::run($this->db, 'check-then-act', 2, pauseMs: 300, sessionId: 10);

        self::assertSame(['yes', 'yes'], $results);        // both receptionists were told yes...
        self::assertSame(2, $this->store->bookedIn(10));   // ...and a session with one place now has two patients
    }

    public function testTheConditionalUpdateNeverOversells(): void
    {
        $this->store->reset(20, 3);
        $results = Race::run($this->db, 'conditional', 12, sessionId: 20);

        self::assertSame(3, count(array_filter($results, static fn ($r) => $r === 'yes')), implode(', ', $results));
        self::assertSame(3, $this->store->bookedIn(20));
    }
}
