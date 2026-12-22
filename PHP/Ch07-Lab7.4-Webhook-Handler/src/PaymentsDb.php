<?php

declare(strict_types=1);

namespace ClinicHub\Payments;

/** Payments' own SQLite database: payment attempts, and events raised for a person to review. */
final class PaymentsDb
{
    public function __construct(private string $path)
    {
    }

    public function open(): \PDO
    {
        $pdo = new \PDO('sqlite:' . $this->path);
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        return $pdo;
    }

    public function create(): void
    {
        $this->open()->exec('CREATE TABLE IF NOT EXISTS PaymentAttempts (Id TEXT PRIMARY KEY, State TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS Reviews (Id INTEGER PRIMARY KEY AUTOINCREMENT, AttemptId TEXT, EventId TEXT, Reason TEXT);');
        // Add the table your handler needs to remember which events it has handled.
    }

    public function addAttempt(string $id, AttemptState $state): void
    {
        $this->open()->prepare('INSERT INTO PaymentAttempts VALUES (?, ?)')->execute([$id, $state->value]);
    }

    public function stateOf(string $attemptId): AttemptState
    {
        $q = $this->open()->prepare('SELECT State FROM PaymentAttempts WHERE Id = ?');
        $q->execute([$attemptId]);
        return AttemptState::from((string) $q->fetchColumn());
    }

    public function reviewsFor(string $attemptId): int
    {
        $q = $this->open()->prepare('SELECT COUNT(*) FROM Reviews WHERE AttemptId = ?');
        $q->execute([$attemptId]);
        return (int) $q->fetchColumn();
    }
}
