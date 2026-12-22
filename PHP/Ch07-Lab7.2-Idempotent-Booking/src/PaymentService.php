<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

final class PaymentService
{
    /** @param (callable(float): void)|null $sleep */
    public function __construct(private PayRiver $payRiver, private $sleep = null)
    {
    }

    public function chargeFor(int $bookingId, float $price): ?string
    {
        for ($attempt = 1; $attempt <= 3; $attempt++) {
            $request = new ChargeRequest(
                idempotencyKey: bin2hex(random_bytes(16)),
                bookingId: $bookingId,
                amount: $price);
            try {
                return $this->payRiver->charge($request);
            } catch (PayRiverTimeout) {
                ($this->sleep ?? static fn (float $s) => usleep((int) ($s * 1e6)))(0.5 * $attempt);
            }
        }
        return null;
    }
}
