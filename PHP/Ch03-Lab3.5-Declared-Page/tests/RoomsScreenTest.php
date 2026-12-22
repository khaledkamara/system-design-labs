<?php

declare(strict_types=1);

namespace ClinicHub\Settings\Tests;

/**
 * The Rooms screen as the lab describes it. These FAIL until you declare RoomModel (step 1).
 * They test behaviour through the engine's HTTP API, so any declaration that behaves right passes.
 */
final class RoomsScreenTest extends SettingsTestCase
{
    public function testAManagerCanAddARoom(): void
    {
        [$status] = $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 1, 'name' => 'Room 1', 'floor' => 0, 'hasUltrasound' => true]);
        self::assertSame(201, $status);
    }

    public function testARoomNeedsANameOfAtMost50Characters(): void
    {
        self::assertSame(400, $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 1, 'floor' => 1])[0]);
        self::assertSame(400, $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 1, 'name' => str_repeat('x', 51), 'floor' => 1])[0]);
    }

    public function testTwoRoomsInOneClinicCannotShareAName(): void
    {
        self::assertSame(201, $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 2, 'name' => 'Scan room', 'floor' => 2])[0]);
        self::assertSame(400, $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 2, 'name' => 'Scan room', 'floor' => 3])[0]);
    }

    public function testReceptionistsSearchByNameAndSortByFloorButCannotEdit(): void
    {
        foreach ([['Blue room', 3], ['Blue corner', 1], ['Red room', 0]] as [$name, $floor]) {
            $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 1, 'name' => $name, 'floor' => $floor]);
        }
        [, $found] = $this->as('receptionist', 'GET', '/api/crud/rooms?f.name=Blue&sort=floor:asc');
        self::assertSame([1, 3], array_column($found['items'] ?? [], 'floor'));
        self::assertSame(403, $this->as('receptionist', 'POST', '/api/crud/rooms', ['clinicId' => 1, 'name' => 'Mine', 'floor' => 1])[0]);
    }

    public function testAnotherChainNeverSeesTheRooms(): void
    {
        $this->as('manager', 'POST', '/api/crud/rooms', ['clinicId' => 1, 'name' => 'Private room', 'floor' => 4], 1);
        [$status, $body] = $this->as('manager', 'GET', '/api/crud/rooms?f.name=Private', null, 2);
        self::assertSame(200, $status);
        self::assertSame(0, $body['total']);
    }
}
