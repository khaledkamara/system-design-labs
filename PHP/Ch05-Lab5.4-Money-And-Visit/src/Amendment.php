<?php

declare(strict_types=1);

namespace ClinicHub\Clinical;

final class Amendment
{
    public function __construct(public readonly string $reason, public readonly string $added, public readonly \DateTimeImmutable $at)
    {
    }
}
