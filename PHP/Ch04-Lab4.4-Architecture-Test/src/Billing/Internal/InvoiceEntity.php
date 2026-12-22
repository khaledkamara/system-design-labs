<?php

declare(strict_types=1);

namespace ClinicHub\Modules\Billing\Internal;

final class InvoiceEntity
{
    public function __construct(public string $id, public int $clinicId, public float $amount, public ?\DateTimeImmutable $paidOn = null)
    {
    }
}
