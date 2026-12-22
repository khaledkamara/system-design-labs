<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Billing\Contracts;

final class InvoicePaid
{
    public function __construct(public readonly string $invoiceId, public readonly int $clinicId,
                                public readonly float $amount, public readonly \DateTimeImmutable $paidOn)
    {
    }
}
