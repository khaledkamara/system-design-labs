<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling;

/** The signed-in caller. "Authorization: Demo <userId>;<tenantId>;<role>" is a valid token (it stands in for real token validation). */
final class User
{
    public function __construct(public readonly string $id, public readonly int $tenantId, public readonly string $role)
    {
    }

    public static function fromToken(string $header): ?self
    {
        if (!str_starts_with($header, 'Demo ')) {
            return null;
        }
        $parts = explode(';', substr($header, 5));
        return count($parts) === 3 ? new self($parts[0], (int) $parts[1], $parts[2]) : null;
    }
}
