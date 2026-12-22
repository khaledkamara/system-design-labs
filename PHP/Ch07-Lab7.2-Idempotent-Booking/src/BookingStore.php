<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

final class BookingStore
{
    public function __construct(private string $path)
    {
    }

    public function open(): \PDO
    {
        $pdo = new \PDO('sqlite:' . $this->path);
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        $pdo->setAttribute(\PDO::ATTR_DEFAULT_FETCH_MODE, \PDO::FETCH_ASSOC);
        return $pdo;
    }

    public function createTables(): void
    {
        $this->open()->exec("CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT,
            PatientId INTEGER NOT NULL, SlotId INTEGER NOT NULL, CreatedAt TEXT NOT NULL DEFAULT (datetime('now')))");
        // Add the tables your idempotency design needs here.
    }

    public function insert(int $patientId, int $slotId): int
    {
        $pdo = $this->open();
        $pdo->prepare('INSERT INTO Bookings (PatientId, SlotId) VALUES (?, ?)')->execute([$patientId, $slotId]);
        return (int) $pdo->lastInsertId();
    }

    /** @return list<array<string, mixed>> */
    public function forPatient(int $patientId): array
    {
        $q = $this->open()->prepare('SELECT Id, PatientId, SlotId FROM Bookings WHERE PatientId = ?');
        $q->execute([$patientId]);
        return $q->fetchAll();
    }
}
