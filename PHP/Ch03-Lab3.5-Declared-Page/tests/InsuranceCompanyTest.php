<?php

declare(strict_types=1);

namespace ClinicHub\Settings\Tests;

/** The book's example screen. These pass from the start: read them to see what the engine does for you. */
final class InsuranceCompanyTest extends SettingsTestCase
{
    public function testNamesAreUniqueWithinAChainButNotAcrossChains(): void
    {
        self::assertSame(201, $this->as('manager', 'POST', '/api/crud/insurance-companies', ['name' => 'Allianz Egypt'], 1)[0]);
        self::assertSame(400, $this->as('manager', 'POST', '/api/crud/insurance-companies', ['name' => 'Allianz Egypt'], 1)[0]);
        self::assertSame(201, $this->as('manager', 'POST', '/api/crud/insurance-companies', ['name' => 'Allianz Egypt'], 2)[0]);
    }

    public function testAPostedChainIdIsIgnored(): void
    {
        // Over-posting: Rahma tries to create a row inside Nile Care.
        self::assertSame(201, $this->as('manager', 'POST', '/api/crud/insurance-companies', ['name' => 'Sneaky Insurer', 'chainId' => 1], 2)[0]);
        self::assertSame(0, $this->as('manager', 'GET', '/api/crud/insurance-companies?f.name=Sneaky', null, 1)[1]['total']);
    }

    public function testAReceptionistMayLookButNotChange(): void
    {
        self::assertSame(200, $this->as('receptionist', 'GET', '/api/crud/insurance-companies')[0]);
        self::assertSame(403, $this->as('receptionist', 'POST', '/api/crud/insurance-companies', ['name' => 'Nope'])[0]);
    }
}
