<?php

declare(strict_types=1);

namespace ClinicHub\History;

/** A PDO connection that records every SELECT it runs, so you can count what the page costs. */
final class Db
{
    /** @var list<string> */
    public array $statements = [];
    private \PDO $pdo;

    public function __construct(string $path)
    {
        $this->pdo = new \PDO("sqlite:$path");
        $this->pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        $this->pdo->setAttribute(\PDO::ATTR_DEFAULT_FETCH_MODE, \PDO::FETCH_ASSOC);
    }

    /** @param list<mixed> $args @return list<array<string, mixed>> */
    public function select(string $sql, array $args = []): array
    {
        $this->statements[] = $sql;
        $q = $this->pdo->prepare($sql);
        $q->execute($args);
        return $q->fetchAll();
    }

    public function pdo(): \PDO
    {
        return $this->pdo;
    }
}
