<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Shared\Helpers;

/** Formats prices for patients. Used by more than one module (see October's rounding bug). */
final class PriceFormatter
{
    public function format(float $amount): string
    {
        return "EGP " . round($amount, 0, PHP_ROUND_HALF_UP);
    }
}
