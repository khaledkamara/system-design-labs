<?php

declare(strict_types=1);

namespace ClinicHub\Starter;

/** Times each hop of a request and returns them in the Server-Timing header (Lab 1.1). */
final class HopTimer
{
    /** @var list<array{string, float}> */
    public array $hops = [];
    private float $started;

    public function __construct()
    {
        $this->started = hrtime(true);
    }

    /** @template T @param callable(): T $hop @return T */
    public function time(string $name, callable $hop): mixed
    {
        $start = hrtime(true);
        try {
            return $hop();
        } finally {
            $this->hops[] = [$name, (hrtime(true) - $start) / 1e6];
        }
    }

    public function header(): string
    {
        $parts = [];
        foreach ($this->hops as $i => [$name, $ms]) {
            $parts[] = sprintf('hop%d;desc="%s";dur=%.1f', $i + 1, $name, $ms);
        }
        $parts[] = sprintf('total;dur=%.1f', (hrtime(true) - $this->started) / 1e6);
        return implode(', ', $parts);
    }
}
