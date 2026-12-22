<?php

declare(strict_types=1);

namespace ClinicHub\Payments;

/**
 * Lab 7.4, step 3. Follow decision note 22: verify the signature; check and record the event id in the same
 * transaction as the effect; move a payment attempt only forward; raise anything that would move it backward for
 * review. An event looks like {"id":"ev_101","type":"charge.succeeded","attemptId":"pa_1"}; the types you will meet
 * are charge.succeeded, charge.failed and charge.refunded. Compare signatures with hash_equals().
 */
final class WebhookHandler
{
    public function __construct(private PaymentsDb $db, private string $signingSecret)
    {
    }

    /** @param string $rawBody the request body exactly as received (the signature covers it) */
    public function handle(string $rawBody, string $signatureHeader): WebhookOutcome
    {
        throw new \LogicException('Lab 7.4: write the handler');
    }
}
