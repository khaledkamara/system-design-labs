<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Loyalty;

/** The Loyalty service's own database. Add what the inbox needs. */
final class LoyaltyDb
{
    public function __construct(private string $path)
    {
        $this->open()->exec('CREATE TABLE IF NOT EXISTS CustomerPoints (CustomerId TEXT PRIMARY KEY, Points INTEGER NOT NULL)');
    }

    public function open(): \PDO
    {
        $pdo = new \PDO('sqlite:' . $this->path);
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        return $pdo;
    }

    public function pointsOf(string $customerId): int
    {
        $q = $this->open()->prepare('SELECT Points FROM CustomerPoints WHERE CustomerId = ?');
        $q->execute([$customerId]);
        return (int) $q->fetchColumn();
    }
}
