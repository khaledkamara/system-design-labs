<?php

declare(strict_types=1);

namespace ClinicHub\Clinical;

/**
 * Part A. An amount of money in one currency. Rules: never negative; adding money in another currency is refused;
 * two instances with the same amount and currency are equal (equals()). About 20 lines when done.
 * Throw \InvalidArgumentException for a bad value and CurrencyMismatch for a mixed-currency sum.
 * Amounts are strings such as "99.50" (bcmath or integer minor units keep them exact; floats don't).
 */
final class Money
{
    public function __construct(string $amount, string $currency)
    {
        throw new \LogicException('Lab 5.4 Part A: not written yet');
    }

    public function amount(): string
    {
        throw new \LogicException('Lab 5.4 Part A: not written yet');
    }

    public function currency(): string
    {
        throw new \LogicException('Lab 5.4 Part A: not written yet');
    }

    public function add(Money $other): Money
    {
        throw new \LogicException('Lab 5.4 Part A: not written yet');
    }

    public function equals(Money $other): bool
    {
        throw new \LogicException('Lab 5.4 Part A: not written yet');
    }
}
