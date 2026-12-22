<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Identity\Internal;

use ClinicHub\Modules\Identity\Contracts\CurrentUser;

final class ClaimsCurrentUser implements CurrentUser
{
    public function userId(): string { return "demo"; }

    public function chainId(): int { return 1; }

    public function hasPermission(string $permission): bool { return true; }
}
