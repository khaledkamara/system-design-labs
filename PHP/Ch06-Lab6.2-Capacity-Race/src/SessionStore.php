<?php

declare(strict_types=1);

namespace ClinicHub\CapacityRace;

/** A test database with one table: each session has a capacity and a count of places taken. */
final class SessionStore
{
    public function __construct(public readonly string $path)
    {
    }

    public function open(): \PDO
    {
        $pdo = new \PDO('sqlite:' . $this->path, options: [\PDO::ATTR_TIMEOUT => 30]);
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        $pdo->exec('PRAGMA busy_timeout = 30000');
        return $pdo;
    }

    public function reset(int $sessionId, int $capacity): void
    {
        $pdo = $this->open();
        $pdo->exec('PRAGMA journal_mode = WAL');
        $pdo->exec('CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY, Capacity INTEGER NOT NULL, Booked INTEGER NOT NULL)');
        $pdo->prepare('DELETE FROM Sessions WHERE Id = ?')->execute([$sessionId]);
        $pdo->prepare('INSERT INTO Sessions (Id, Capacity, Booked) VALUES (?, ?, 0)')->execute([$sessionId, $capacity]);
    }

    public function bookedIn(int $sessionId): int
    {
        $q = $this->open()->prepare('SELECT Booked FROM Sessions WHERE Id = ?');
        $q->execute([$sessionId]);
        return (int) $q->fetchColumn();
    }
}
