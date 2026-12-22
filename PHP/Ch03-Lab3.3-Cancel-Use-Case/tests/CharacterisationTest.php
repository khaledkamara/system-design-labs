<?php

declare(strict_types=1);

namespace ClinicHub\Cancel\Tests;

/**
 * Step 1 of the lab: describe what the old cancel action does TODAY, right or wrong, before you move it.
 * One example is written for you. Add three to five more, including one at the edge of the no-show window.
 * Tools: $this->seedBooking($chainId, $startUtc, $status), $this->statusOf($id), $this->smsTexts(). Nile Care is chain 1.
 */
final class CharacterisationTest extends OldControllerTestCase
{
    public function testCancellingAnUnknownBookingReturns404(): void
    {
        self::assertSame(404, $this->cancel(999999)->status);
    }
}
