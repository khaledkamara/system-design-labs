<?php

declare(strict_types=1);

namespace ClinicHub\Cancel;

/**
 * The cancel action from ClinicHub's old controller (workbook Lab 3.3), in PHP, on SQLite. The workbook prints it
 * in C#; the logic is the same line for line. Pin down what it does with characterisation tests before you change it.
 */
final class OldBookingsController
{
    private const NILE_CARE_ID = 1;
    private string $db;
    private string $smsUrl;

    public function __construct()
    {
        $this->db = getenv('CANCEL_LAB_DB') ?: 'cancel-lab.db';
        $this->smsUrl = getenv('SMS_URL') ?: 'http://localhost:5999/sms';
    }

    public function cancel(Request $request): Response
    {
        $id = (int) $request->params['id'];
        $conn = new \PDO('sqlite:' . $this->db);
        $q = $conn->prepare('SELECT * FROM Bookings WHERE Id = ?');
        $q->execute([$id]);
        $b = $q->fetch(\PDO::FETCH_ASSOC);
        if ($b === false) {
            return new Response(404);
        }
        if ($b['Status'] === 'Cancelled') {
            return new Response(400, 'Already cancelled');
        }
        $noShowHours = (int) $b['ChainId'] === self::NILE_CARE_ID ? 4 : 2;
        $startUtc = new \DateTimeImmutable($b['StartUtc']);
        $status = new \DateTimeImmutable('now') > $startUtc->modify("-$noShowHours hours") ? 'NoShow' : 'Cancelled';
        $conn->prepare('UPDATE Bookings SET Status = ? WHERE Id = ?')->execute([$status, $id]);
        file_get_contents($this->smsUrl, false, stream_context_create(['http' => [
            'method' => 'POST', 'header' => 'Content-Type: text/plain',
            'content' => 'Your visit on ' . $startUtc->format('d M H:i') . ' is cancelled',
        ]]));
        return new Response(200, ['status' => $status]);
    }

    public static function createTables(string $path): void
    {
        (new \PDO("sqlite:$path"))->exec('CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, '
            . 'ChainId INTEGER NOT NULL, PatientId INTEGER NOT NULL, StartUtc TEXT NOT NULL, Status TEXT NOT NULL)');
    }
}
