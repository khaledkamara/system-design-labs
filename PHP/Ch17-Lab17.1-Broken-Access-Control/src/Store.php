<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling;

/** Two tenants: 1 is Nile Care, 2 is Rahma. In-memory data, so the lab is about the checks, not the storage. */
final class Store
{
    /** @var list<array<string, mixed>> */
    public array $patients = [
        ['id' => 501, 'tenantId' => 1, 'fullName' => 'Mariam Hassan', 'nationalId' => '29001011234567', 'userId' => 'pt_mariam'],
        ['id' => 502, 'tenantId' => 1, 'fullName' => 'Youssef Ali', 'nationalId' => '28505051234567', 'userId' => 'pt_youssef'],
        ['id' => 601, 'tenantId' => 2, 'fullName' => 'Nour Ibrahim', 'nationalId' => '29512121234567', 'userId' => 'pt_nour'],
    ];
    /** @var list<array<string, mixed>> */
    public array $clinics = [
        ['id' => 12, 'tenantId' => 1, 'name' => 'Nile Care Smouha'],
        ['id' => 13, 'tenantId' => 1, 'name' => 'Nile Care Dokki'],
        ['id' => 21, 'tenantId' => 2, 'name' => 'Rahma Heliopolis'],
    ];
    /** @var list<array<string, mixed>> */
    public array $appointments = [
        ['id' => 9001, 'tenantId' => 1, 'clinicId' => 12, 'patientId' => 501, 'startsAt' => '2026-12-23T10:30:00+02:00', 'status' => 'Booked'],
        ['id' => 9002, 'tenantId' => 1, 'clinicId' => 12, 'patientId' => 502, 'startsAt' => '2026-12-23T11:00:00+02:00', 'status' => 'Booked'],
        ['id' => 9101, 'tenantId' => 2, 'clinicId' => 21, 'patientId' => 601, 'startsAt' => '2026-12-23T09:00:00+02:00', 'status' => 'Booked'],
    ];
    /** @var list<array<string, mixed>> */
    public array $exports = [
        ['id' => 1, 'tenantId' => 1, 'createdBy' => 'nc_manager', 'content' => "clinic,revenue\nSmouha,412000"],
        ['id' => 2, 'tenantId' => 2, 'createdBy' => 'rh_manager', 'content' => "clinic,revenue\nHeliopolis,388000"],
        ['id' => 3, 'tenantId' => 1, 'createdBy' => 'nc_reception', 'content' => "name,phone\nMariam Hassan,+201000000001"],
    ];
    /** @var array<string, string> */
    public array $adminSettings = ['smsProviderApiKey' => 'lab-only-not-a-real-key', 'maintenanceMode' => 'off'];
}
