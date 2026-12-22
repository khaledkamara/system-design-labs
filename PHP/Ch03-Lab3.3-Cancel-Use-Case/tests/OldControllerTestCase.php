<?php

declare(strict_types=1);

namespace ClinicHub\Cancel\Tests;

use ClinicHub\Cancel\App;
use ClinicHub\Cancel\Request;
use ClinicHub\Cancel\Response;
use ClinicHub\Cancel\Router;
use PHPUnit\Framework\TestCase;

/**
 * Runs the old controller for characterisation tests: a fresh SQLite file, and a fake SMS provider listening on a
 * real local port (the old code makes its own HTTP call, so nothing can be swapped in).
 */
abstract class OldControllerTestCase extends TestCase
{
    private static mixed $smsServer = null;
    private static string $smsLog = '';
    private static int $smsPort = 0;
    protected Router $app;
    protected string $db;

    public static function setUpBeforeClass(): void
    {
        $socket = stream_socket_server('tcp://127.0.0.1:0');
        self::$smsPort = (int) substr(strrchr(stream_socket_get_name($socket, false), ':'), 1);
        fclose($socket);
        self::$smsLog = tempnam(sys_get_temp_dir(), 'sms');
        self::$smsServer = proc_open([PHP_BINARY, '-S', '127.0.0.1:' . self::$smsPort, __DIR__ . '/sms-server.php'],
            [1 => ['file', '/dev/null', 'w'], 2 => ['file', '/dev/null', 'w']], $pipes, null, ['SMS_LOG' => self::$smsLog]);
        for ($i = 0; $i < 50 && !@fsockopen('127.0.0.1', self::$smsPort); $i++) {
            usleep(100_000);
        }
    }

    public static function tearDownAfterClass(): void
    {
        proc_terminate(self::$smsServer);
        @unlink(self::$smsLog);
    }

    protected function setUp(): void
    {
        $this->db = tempnam(sys_get_temp_dir(), 'cancel');
        file_put_contents(self::$smsLog, '');
        putenv('CANCEL_LAB_DB=' . $this->db);
        putenv('SMS_URL=http://127.0.0.1:' . self::$smsPort . '/sms');
        $this->app = App::make();
    }

    protected function tearDown(): void
    {
        @unlink($this->db);
    }

    protected function cancel(int $id): Response
    {
        return $this->app->handle(new Request('POST', "/bookings/cancel/$id"));
    }

    /** Puts a booking straight into the table and returns its id. */
    protected function seedBooking(int $chainId, \DateTimeImmutable $startUtc, string $status = 'Booked', int $patientId = 1): int
    {
        $pdo = new \PDO('sqlite:' . $this->db);
        $pdo->prepare('INSERT INTO Bookings (ChainId, PatientId, StartUtc, Status) VALUES (?, ?, ?, ?)')
            ->execute([$chainId, $patientId, $startUtc->format(DATE_ATOM), $status]);
        return (int) $pdo->lastInsertId();
    }

    protected function statusOf(int $id): string
    {
        $q = (new \PDO('sqlite:' . $this->db))->prepare('SELECT Status FROM Bookings WHERE Id = ?');
        $q->execute([$id]);
        return (string) $q->fetchColumn();
    }

    /** @return list<string> every SMS text the old code sent, in order */
    protected function smsTexts(): array
    {
        return array_values(array_filter(explode("\n", (string) file_get_contents(self::$smsLog))));
    }
}
