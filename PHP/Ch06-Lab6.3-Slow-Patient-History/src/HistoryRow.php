<?php

declare(strict_types=1);

namespace ClinicHub\History;

final class HistoryRow
{
    /** @param list<string> $procedureCodes */
    public function __construct(public readonly string $serviceDate, public readonly string $clinician, public readonly array $procedureCodes)
    {
    }
}
