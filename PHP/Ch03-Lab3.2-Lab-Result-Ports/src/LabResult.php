<?php

declare(strict_types=1);

namespace ClinicHub\LabResults;

/** One set of results for one patient's lab order, whichever provider it came from. */
final class LabResult
{
    /** @param list<ResultLine> $lines */
    public function __construct(
        public readonly string $id,
        public readonly int $chainId,
        public readonly int $patientId,
        public readonly int $orderingDoctorId,
        public readonly string $providerOrderRef,
        public readonly \DateTimeImmutable $collectedAt,
        public readonly array $lines,
    ) {
    }

    public function isAbnormal(): bool
    {
        foreach ($this->lines as $line) {
            if ($line->flag !== ResultFlag::Normal) {
                return true;
            }
        }
        return false;
    }
}
