<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Scheduling\Internal;

use ClinicHub\Modules\Shared\Helpers\PriceFormatter;

final class BookAppointment
{
    public function __construct(private PriceFormatter $prices)
    {
    }

    public function confirmationText(float $price): string
    {
        return "Booked. You will pay {$this->prices->format($price)} at the clinic.";
    }
}
