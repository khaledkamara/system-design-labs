<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi\Tests;

use ClinicHub\PartnerApi\Request;
use ClinicHub\PartnerApi\Response;
use ClinicHub\PartnerApi\Router;

/** The partner call centre's software: one key per booking, retries on a timeout. $lostReplies: replies the network loses. */
final class PartnerSoftware
{
    public function __construct(private Router $app, private int $lostReplies = 0)
    {
    }

    /** @param array<string, mixed> $body */
    public function book(array $body, string $idempotencyKey): Response
    {
        for ($attempt = 1; $attempt <= 4; $attempt++) {
            $response = $this->app->handle(new Request('POST', '/bookings', headers: ['idempotency-key' => $idempotencyKey], body: $body));
            if ($this->lostReplies > 0) {      // ClinicHub handled the request, but the reply never arrives
                $this->lostReplies--;
                continue;
            }
            return $response;
        }
        throw new \RuntimeException('gave up');
    }
}
