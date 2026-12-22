<?php

declare(strict_types=1);

namespace ClinicHub\PartnerContracts;

final class VersionPipeline
{
    /** @var list<VersionChange> */
    private array $newestFirst;

    /** @param list<VersionChange> $changes */
    public function __construct(array $changes)
    {
        usort($changes, static fn ($a, $b) => strcmp($b->introducedIn(), $a->introducedIn()));
        $this->newestFirst = $changes;
    }

    /** @param array<string, mixed> $current @return array<string, mixed> */
    public function forPartner(array $current, string $pinnedVersion): array
    {
        $response = $current;    // arrays are copied, so the current response is never changed
        foreach ($this->newestFirst as $change) {
            if ($change->introducedIn() > $pinnedVersion) {
                $response = $change->downgrade($response);
            }
        }
        return $response;
    }
}
