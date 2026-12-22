<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling;

final class Request
{
    /** @param array<string, string> $query @param array<string, string> $params */
    public function __construct(
        public readonly string $method,
        public readonly string $path,
        public readonly array $query = [],
        public readonly ?User $user = null,
        public array $params = [],
    ) {
    }
}
