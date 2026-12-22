<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Clinics\Internal;

use ClinicHub\Modules\Identity\Contracts\CurrentUser;

/** The rooms settings screen. Needs to know who is signed in. */
final class RoomsPage
{
    public function __construct(private CurrentUser $user)
    {
    }

    public function canEdit(): bool
    {
        return $this->user->hasPermission("rooms.edit");
    }
}
