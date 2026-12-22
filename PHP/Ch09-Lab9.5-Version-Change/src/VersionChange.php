<?php

declare(strict_types=1);

namespace ClinicHub\PartnerContracts;

/**
 * One change to the partner API's response, and how to undo it for partners pinned to an older version. The API
 * always builds the current response, then runs it back through every change newer than the partner's pin.
 */
interface VersionChange
{
    /** The version that introduced the change, as Y-m-d. */
    public function introducedIn(): string;

    /**
     * Turns a response in the new shape into the shape the version before this one returned.
     * @param array<string, mixed> $response @return array<string, mixed>
     */
    public function downgrade(array $response): array;
}
