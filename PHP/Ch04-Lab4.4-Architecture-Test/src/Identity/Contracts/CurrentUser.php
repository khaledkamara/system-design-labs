<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Identity\Contracts;

interface CurrentUser
{
    public function userId(): string;

    public function chainId(): int;

    public function hasPermission(string $permission): bool;
}
