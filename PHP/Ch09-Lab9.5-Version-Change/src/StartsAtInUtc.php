<?php

declare(strict_types=1);

namespace ClinicHub\PartnerContracts;

/**
 * Lab 9.5, Part A. Since version 2026-12-01 an appointment carries "startsAt" in UTC with an offset and a
 * "clinicTimeZone" (an IANA name such as "Africa/Cairo"). Partners pinned to 2026-11-01 expect "startTime": the
 * clinic's local time with no offset, such as "2026-12-23T10:30:00". Every other field stays as it is.
 */
final class StartsAtInUtc implements VersionChange
{
    public function introducedIn(): string
    {
        return '2026-12-01';
    }

    public function downgrade(array $response): array
    {
        throw new \LogicException('Lab 9.5 Part A: write the version change');
    }
}
