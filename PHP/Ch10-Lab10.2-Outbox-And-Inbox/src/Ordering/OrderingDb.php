<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Ordering;

/** Ordering's own database. Add what the outbox needs. */
final class OrderingDb
{
    public function __construct(private string $path)
    {
        $this->open()->exec('CREATE TABLE IF NOT EXISTS Orders (Id TEXT PRIMARY KEY, CustomerId TEXT NOT NULL, Total REAL NOT NULL, PlacedAt TEXT NOT NULL)');
    }

    public function open(): \PDO
    {
        $pdo = new \PDO('sqlite:' . $this->path);
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        return $pdo;
    }
}
