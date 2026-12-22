<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling;

final class Response
{
    public function __construct(public readonly int $status, public readonly mixed $body = null, public readonly string $contentType = 'application/json')
    {
    }
}
