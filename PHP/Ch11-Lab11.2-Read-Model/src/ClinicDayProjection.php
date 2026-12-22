<?php

declare(strict_types=1);

namespace ClinicHub\Reporting;

use ClinicHub\Reporting\Events\IntegrationEvent;

/**
 * Lab 11.2. Builds the dashboard's read model from the events, in Reporting's own SQLite database.
 * Step 1: design the table (create it in createTables). Step 2: the AppointmentCancelled handler, safe to receive
 * twice. The other events are here so the dashboard is complete. Days are the clinic's calendar day; the lab's
 * clinics are all in Egypt (Africa/Cairo).
 */
final class ClinicDayProjection
{
    public function __construct(private string $path)
    {
    }

    public function open(): \PDO
    {
        $pdo = new \PDO('sqlite:' . $this->path);
        $pdo->setAttribute(\PDO::ATTR_ERRMODE, \PDO::ERRMODE_EXCEPTION);
        return $pdo;
    }

    public function createTables(): void
    {
        throw new \LogicException("Lab 11.2 step 1: design the read model's table");
    }

    public function handle(IntegrationEvent $event): void
    {
        throw new \LogicException('Lab 11.2 step 2: write the handlers');
    }

    /** The dashboard's row for one clinic and day, Y-m-d (zeros when nothing happened). */
    public function get(int $clinicId, string $day): ClinicDay
    {
        throw new \LogicException('Lab 11.2');
    }
}
