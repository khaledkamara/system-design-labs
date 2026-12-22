<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Tests;

/** The module list the architecture test works from: each module's namespace, and the part others must not use. */
final class Modules
{
    /** @return list<array{name: string, namespace: string, internal: string}> */
    public static function all(): array
    {
        $m = static fn (string $name, string $ns, string $internal) => ['name' => $name, 'namespace' => $ns, 'internal' => $internal];
        return [
            $m('Billing', 'ClinicHub\Modules\Billing', 'ClinicHub\Modules\Billing\Internal'),
            $m('Notifications', 'ClinicHub\Modules\Notifications', 'ClinicHub\Modules\Notifications\Internal'),
            $m('Reporting', 'ClinicHub\Modules\Reporting', 'ClinicHub\Modules\Reporting\Internal'),
            $m('Scheduling', 'ClinicHub\Modules\Scheduling', 'ClinicHub\Modules\Scheduling\Internal'),
            $m('Clinics', 'ClinicHub\Modules\Clinics', 'ClinicHub\Modules\Clinics\Internal'),
            $m('Patients', 'ClinicHub\Modules\Patients', 'ClinicHub\Modules\Patients\Internal'),
            $m('Identity', 'ClinicHub\Modules\Identity', 'ClinicHub\Modules\Identity'),
            $m('Shared', 'ClinicHub\Modules\Shared', 'ClinicHub\Modules\Shared'),
        ];
    }
}
