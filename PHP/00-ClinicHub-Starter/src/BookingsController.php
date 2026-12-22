<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

/**
 * ClinicHub's booking code as Chapter 1 finds it: rules, SQL and the call to the SMS provider all live in the
 * controller, and the patient waits for every step. Later chapters take this apart; here it is the "before".
 */
final class BookingsController
{
    private const NILE_CARE_ID = 1;

    public function __construct(private string $dbPath, private SmsProvider $sms)
    {
    }

    public function book(Request $request, HopTimer $hops): Response
    {
        $body = is_array($request->body) ? $request->body : [];
        $db = Database::connect($this->dbPath);

        $session = $hops->time('db: read session', fn () => $this->one($db,
            'SELECT Id, ChainId, StartUtc, Capacity FROM Sessions WHERE Id = ?', [$body['sessionId'] ?? 0]));
        if ($session === null) {
            return new Response(404, 'Unknown session');
        }
        $patient = $hops->time('db: read patient', fn () => $this->one($db,
            'SELECT Id, Phone FROM Patients WHERE Id = ?', [$body['patientId'] ?? 0]));
        if ($patient === null) {
            return new Response(400, 'Unknown patient');
        }
        $taken = $hops->time('db: count bookings', fn () => (int) $this->one($db,
            "SELECT COUNT(*) AS n FROM Bookings WHERE SessionId = ? AND Status = 'Booked'", [$session['Id']])['n']);
        if ($taken >= (int) $session['Capacity']) {
            return new Response(409, 'Session is full');
        }
        $id = $hops->time('db: insert booking', function () use ($db, $session, $patient) {
            $db->prepare("INSERT INTO Bookings (ChainId, SessionId, PatientId, StartUtc, Status) VALUES (?, ?, ?, ?, 'Booked')")
               ->execute([$session['ChainId'], $session['Id'], $patient['Id'], $session['StartUtc']]);
            return (int) $db->lastInsertId();
        });

        // The patient is still waiting while we talk to the SMS provider.
        $start = new \DateTimeImmutable($session['StartUtc']);
        $hops->time('sms: send confirmation', fn () => $this->sms->send($patient['Phone'],
            'Your visit on ' . $start->format('d M H:i') . ' is booked'));

        return new Response(200, ['id' => $id, 'status' => 'Booked']);
    }

    public function cancel(Request $request, HopTimer $hops): Response
    {
        $id = (int) $request->params['id'];
        $db = Database::connect($this->dbPath);
        $b = $hops->time('db: read booking', fn () => $this->one($db, 'SELECT * FROM Bookings WHERE Id = ?', [$id]));
        if ($b === null) {
            return new Response(404);
        }
        if ($b['Status'] === 'Cancelled') {
            return new Response(400, 'Already cancelled');
        }
        $noShowHours = (int) $b['ChainId'] === self::NILE_CARE_ID ? 4 : 2;
        $start = new \DateTimeImmutable($b['StartUtc']);
        $status = new \DateTimeImmutable('now') > $start->modify("-$noShowHours hours") ? 'NoShow' : 'Cancelled';
        $hops->time('db: update booking', fn () => $db->prepare('UPDATE Bookings SET Status = ? WHERE Id = ?')->execute([$status, $id]));
        $phone = $this->one($db, 'SELECT Phone FROM Patients WHERE Id = ?', [$b['PatientId']])['Phone'] ?? '';
        $hops->time('sms: send cancellation', fn () => $this->sms->send($phone, 'Your visit on ' . $start->format('d M H:i') . ' is cancelled'));
        return new Response(200, ['status' => $status]);
    }

    public function list(Request $request, HopTimer $hops): Response
    {
        $db = Database::connect($this->dbPath);
        $rows = $hops->time('db: list bookings', function () use ($db, $request) {
            $q = $db->prepare('SELECT * FROM Bookings WHERE PatientId = ? ORDER BY StartUtc');
            $q->execute([$request->query()['patientId'] ?? 0]);
            return $q->fetchAll();
        });
        return new Response(200, $rows);
    }

    /** @param list<mixed> $args @return array<string, mixed>|null */
    private function one(\PDO $db, string $sql, array $args): ?array
    {
        $q = $db->prepare($sql);
        $q->execute($args);
        return $q->fetch() ?: null;
    }
}
