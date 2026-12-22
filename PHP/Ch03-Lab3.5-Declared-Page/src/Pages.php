<?php

declare(strict_types=1);

namespace ClinicHub\Settings;

final class Pages
{
    /**
     * Every declared screen. Lab 3.5, step 1: declare the Rooms screen as RoomModel (src/RoomModel.php): page id
     * "rooms", permission "rooms". Rooms have a clinic, a name, a floor and whether they have an ultrasound machine.
     * Add it here. tests/RoomsScreenTest.php tells you when it behaves as the lab asks.
     *
     * @return list<class-string>
     */
    public static function all(): array
    {
        return [ClinicModel::class, InsuranceCompanyModel::class];
    }
}
