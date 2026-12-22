<?php

declare(strict_types=1);

namespace ClinicHub\Clinical\Tests;

use ClinicHub\Clinical\CurrencyMismatch;
use ClinicHub\Clinical\Money;
use PHPUnit\Framework\TestCase;

/** Part A's rules. These fail until Money is written. */
final class MoneyTest extends TestCase
{
    public function testMoneyIsNeverNegative(): void
    {
        $this->expectException(\InvalidArgumentException::class);
        new Money('-1', 'EGP');
    }

    public function testMoneyInOneCurrencyAddsUp(): void
    {
        $total = (new Money('150', 'EGP'))->add(new Money('50.25', 'EGP'));
        self::assertTrue($total->equals(new Money('200.25', 'EGP')));
        self::assertSame('EGP', $total->currency());
    }

    public function testMoneyInTwoCurrenciesDoesNotAdd(): void
    {
        $this->expectException(CurrencyMismatch::class);
        (new Money('10', 'EGP'))->add(new Money('10', 'SAR'));
    }

    public function testSameAmountAndCurrencyAreEqual(): void
    {
        self::assertTrue((new Money('99.50', 'EGP'))->equals(new Money('99.5', 'EGP')));
        self::assertFalse((new Money('99.50', 'EGP'))->equals(new Money('99.50', 'SAR')));
    }
}
