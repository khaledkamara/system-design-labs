<?php

declare(strict_types=1);

namespace ClinicHub\LabResults;

final class ResultLine
{
    public function __construct(
        public readonly string $testCode,
        public readonly string $value,
        public readonly string $unit,
        public readonly ResultFlag $flag,
    ) {
    }
}
