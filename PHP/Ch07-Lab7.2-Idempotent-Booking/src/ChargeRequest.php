<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

// Lab 7.2, Part B: the workbook's retry loop, around a payment provider that honours idempotency keys.

final class ChargeRequest
{
    public function __construct(public readonly string $idempotencyKey, public readonly int $bookingId, public readonly float $amount)
    {
    }
}
