<?php

declare(strict_types=1);

namespace ClinicHub\History;

/** A visit as an ORM with lazy loading hands it to you (Doctrine's default, for example): the clinician and the
 *  procedures load on first touch. */
final class Visit
{
    public readonly int $id;
    public readonly int $clinicianId;
    public readonly string $serviceDate;

    /** @param array<string, mixed> $row */
    public function __construct(private Db $db, array $row)
    {
        $this->id = (int) $row['Id'];
        $this->clinicianId = (int) $row['ClinicianId'];
        $this->serviceDate = (string) $row['ServiceDate'];
    }

    public function clinicianName(): string
    {
        return (string) $this->db->select('SELECT FullName FROM Clinicians WHERE Id = ?', [$this->clinicianId])[0]['FullName'];
    }

    /** @return list<string> */
    public function procedures(): array
    {
        return array_column($this->db->select('SELECT Code FROM Procedures WHERE VisitId = ?', [$this->id]), 'Code');
    }
}
