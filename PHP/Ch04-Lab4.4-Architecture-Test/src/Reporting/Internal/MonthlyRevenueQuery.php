<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Reporting\Internal;

use ClinicHub\Modules\Billing\Internal\InvoiceEntity;

final class MonthlyRevenueQuery
{
    /** @param list<InvoiceEntity> $invoices */
    public function total(array $invoices, int $clinicId, int $year, int $month): float
    {
        $total = 0.0;
        foreach ($invoices as $i) {
            if ($i->clinicId === $clinicId && $i->paidOn?->format("Y-n") === "$year-$month") {
                $total += $i->amount;
            }
        }
        return $total;
    }
}
