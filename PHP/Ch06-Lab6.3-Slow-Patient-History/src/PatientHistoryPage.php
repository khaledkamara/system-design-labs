<?php

declare(strict_types=1);

namespace ClinicHub\History;

/** The "Patient history" page (workbook Lab 6.3). Rewrite load() as one projection with a sargable condition.
 *  The rows it returns must stay the same. */
final class PatientHistoryPage
{
    public function __construct(private Db $db)
    {
    }

    /** @return list<HistoryRow> */
    public function load(int $patientId): array
    {
        $visits = array_map(fn ($row) => new Visit($this->db, $row), $this->db->select(
            "SELECT v.* FROM Visits v
             WHERE v.PatientId = ? AND CAST(strftime('%Y', v.ServiceDate) AS INTEGER) >= ?
             ORDER BY v.ServiceDate DESC",
            [$patientId, (int) date('Y') - 2]));

        $rows = [];
        foreach ($visits as $v) {
            $rows[] = new HistoryRow(
                $v->serviceDate,
                $v->clinicianName(),     // lazy loading
                $v->procedures(),        // lazy loading
            );
        }
        return $rows;
    }
}
