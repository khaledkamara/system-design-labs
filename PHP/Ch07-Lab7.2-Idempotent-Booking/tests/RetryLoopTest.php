<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi\Tests;

use ClinicHub\PartnerApi\ChargeRequest;
use ClinicHub\PartnerApi\PaymentService;
use ClinicHub\PartnerApi\PayRiver;
use ClinicHub\PartnerApi\PayRiverTimeout;
use PHPUnit\Framework\TestCase;

/** Part B. Fails until the bug in PaymentService's retry loop is fixed. */
final class RetryLoopTest extends TestCase
{
    public function testATimeoutAfterTheChargeDoesNotChargeThePatientTwice(): void
    {
        // Charges once per idempotency key, like the real one. This time it charges the card, then times out, once.
        $payRiver = new class implements PayRiver {
            /** @var array<string, string> */
            public array $charges = [];
            private int $timeoutsLeft = 1;

            public function charge(ChargeRequest $request): string
            {
                $this->charges[$request->idempotencyKey] ??= 'ch_' . (count($this->charges) + 1);
                if ($this->timeoutsLeft-- > 0) {
                    throw new PayRiverTimeout();
                }
                return $this->charges[$request->idempotencyKey];
            }
        };
        $result = (new PaymentService($payRiver, static fn () => null))->chargeFor(42, 350.0);

        self::assertNotNull($result);
        self::assertCount(1, $payRiver->charges);
    }
}
