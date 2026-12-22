<?php

declare(strict_types=1);

namespace ClinicHub\Clinical;

/** Recorded when a visit is completed. Lab 5.5 Part B asks which fields it should carry. */
final class VisitCompleted
{
    public function __construct(public readonly string $visitId)
    {
    }
}
