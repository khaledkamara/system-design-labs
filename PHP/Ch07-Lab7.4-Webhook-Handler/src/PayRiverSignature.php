<?php

declare(strict_types=1);

namespace ClinicHub\Payments;

/**
 * How PayRiver (an invented provider) signs webhooks: an HMAC-SHA256 of the raw body with a secret shared with
 * ClinicHub, sent as "PayRiver-Signature: sha256=<hex>". Real providers work much the same way.
 */
final class PayRiverSignature
{
    public static function sign(string $body, string $secret): string
    {
        return 'sha256=' . hash_hmac('sha256', $body, $secret);
    }
}
