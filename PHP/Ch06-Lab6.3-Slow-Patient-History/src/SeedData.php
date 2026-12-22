<?php

declare(strict_types=1);

namespace ClinicHub\History;

/**
 * 40 clinicians, 400 patients, about 40,000 visits. Patient 7 has 120 visits in the last two years, and 30 much older
 * ones. The real table has 14 million rows; the shape is what matters. As in the lab, the only index on Visits is on
 * PatientId.
 */
final class SeedData
{
    public const SLOW_PATIENT = 7;

    public static function create(string $path, \DateTimeImmutable $today): void
    {
        @unlink($path);
        mt_srand(42);
        $pdo = new \PDO("sqlite:$path");
        $pdo->exec(<<<'SQL'
            CREATE TABLE Clinicians (Id INTEGER PRIMARY KEY, FullName TEXT NOT NULL);
            CREATE TABLE Visits (Id INTEGER PRIMARY KEY, PatientId INTEGER NOT NULL, ClinicianId INTEGER NOT NULL,
                                 ServiceDate TEXT NOT NULL, Notes TEXT NOT NULL);
            CREATE INDEX IX_Visits_PatientId ON Visits (PatientId);
            CREATE TABLE Procedures (Id INTEGER PRIMARY KEY, VisitId INTEGER NOT NULL, Code TEXT NOT NULL);
            CREATE INDEX IX_Procedures_VisitId ON Procedures (VisitId);
            SQL);
        $pdo->beginTransaction();
        $c = $pdo->prepare('INSERT INTO Clinicians VALUES (?, ?)');
        for ($i = 1; $i <= 40; $i++) {
            $c->execute([$i, "Dr. Clinician $i"]);
        }
        $v = $pdo->prepare('INSERT INTO Visits VALUES (?, ?, ?, ?, ?)');
        $p = $pdo->prepare('INSERT INTO Procedures (VisitId, Code) VALUES (?, ?)');
        $codes = ['97110', '97124', '97140', '97530', '99213'];
        $id = 0;
        $add = static function (int $patient, \DateTimeImmutable $day) use (&$id, $v, $p, $codes): void {
            $v->execute([++$id, $patient, mt_rand(1, 40), $day->format('Y-m-d'), str_repeat('n', 400)]);
            for ($k = 0; $k < 1 + $id % 3; $k++) {
                $p->execute([$id, $codes[mt_rand(0, 4)]]);
            }
        };
        for ($i = 0; $i < 120; $i++) {
            $add(self::SLOW_PATIENT, $today->modify('-' . ($i * 5 + 1) . ' days'));
        }
        for ($i = 0; $i < 30; $i++) {
            $add(self::SLOW_PATIENT, $today->modify('-4 years')->modify('-' . ($i * 7) . ' days'));
        }
        for ($patient = 1; $patient <= 400; $patient++) {
            if ($patient !== self::SLOW_PATIENT) {
                for ($i = 0; $i < 100; $i++) {
                    $add($patient, $today->modify('-' . mt_rand(1, 1500) . ' days'));
                }
            }
        }
        $pdo->commit();
    }
}
