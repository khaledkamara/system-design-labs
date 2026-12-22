<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

/** ClinicHub's database as Chapter 1 finds it: one SQLite file. ChainId is the clinic chain (the tenant). */
final class Database
{
    public const NILE_CARE = 1;
    public const RAHMA = 2;

    public static function connect(string $path): \PDO
    {
        $pdo = new \PDO("sqlite:$path");
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        $pdo->setAttribute(\PDO::ATTR_DEFAULT_FETCH_MODE, \PDO::FETCH_ASSOC);
        return $pdo;
    }

    public static function createAndSeed(string $path, ?\DateTimeImmutable $now = null): void
    {
        $now ??= new \DateTimeImmutable('now', new \DateTimeZone('UTC'));
        $db = self::connect($path);
        $db->exec(<<<'SQL'
            CREATE TABLE IF NOT EXISTS Patients (Id INTEGER PRIMARY KEY, ChainId INTEGER, FullName TEXT, Phone TEXT);
            CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY, ChainId INTEGER, DoctorId INTEGER,
                                                 StartUtc TEXT, Minutes INTEGER, Capacity INTEGER);
            CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, ChainId INTEGER, SessionId INTEGER,
                                                 PatientId INTEGER, StartUtc TEXT, Status TEXT);
            SQL);
        if ((int) $db->query('SELECT COUNT(*) FROM Patients')->fetchColumn() > 0) {
            return;
        }
        $patients = $db->prepare('INSERT INTO Patients VALUES (?, ?, ?, ?)');
        foreach ([[1, self::NILE_CARE, 'Mariam Hassan', '+201000000001'], [2, self::NILE_CARE, 'Youssef Ali', '+201000000002'],
                  [3, self::RAHMA, 'Nour Ibrahim', '+201000000003']] as $row) {
            $patients->execute($row);
        }
        $tomorrow = $now->modify('tomorrow');
        $sessions = $db->prepare('INSERT INTO Sessions VALUES (?, ?, ?, ?, ?, ?)');
        foreach ([[1, self::NILE_CARE, 1, '+8 hours 30 minutes', 30, 1], [2, self::NILE_CARE, 1, '+9 hours', 30, 1],
                  [3, self::NILE_CARE, 2, '+10 hours', 60, 4], [4, self::RAHMA, 3, '+7 hours', 30, 1]] as [$id, $chain, $doctor, $at, $min, $cap]) {
            $sessions->execute([$id, $chain, $doctor, $tomorrow->modify($at)->format(DATE_ATOM), $min, $cap]);
        }
    }
}
