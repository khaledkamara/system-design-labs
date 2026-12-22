<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

/** Stands in for the outside SMS provider's HTTP API: slow, and sometimes it fails. */
final class SmsProvider
{
    /** @var list<array{string, string}> */
    public array $sent = [];

    public function __construct(private int $minDelayMs = 300, private int $maxDelayMs = 1200, private float $failureRate = 0.1)
    {
    }

    public function send(string $phone, string $text): void
    {
        usleep(random_int($this->minDelayMs, max($this->minDelayMs, $this->maxDelayMs)) * 1000);
        if (mt_rand() / mt_getrandmax() < $this->failureRate) {
            throw new \RuntimeException('SMS provider: 503 Service Unavailable');
        }
        $this->sent[] = [$phone, $text];
    }
}
