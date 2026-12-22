<?php

declare(strict_types=1);

namespace ClinicHub\LabResults\Tests;

use ClinicHub\LabResults\LabResult;
use ClinicHub\LabResults\ResultFlag;
use ClinicHub\LabResults\ResultLine;
use PHPUnit\Framework\TestCase;

final class LabResultTest extends TestCase
{
    public function testAResultWithAnyFlaggedLineIsAbnormal(): void
    {
        $result = new LabResult('r-1', 1, 7, 1, 'NC-RAD-1001', new \DateTimeImmutable(),
            [new ResultLine('HB', '13.5', 'g/dL', ResultFlag::Normal), new ResultLine('K', '6.1', 'mmol/L', ResultFlag::High)]);
        self::assertTrue($result->isAbnormal());
    }

    // When your ports exist, try a use case test here with in-memory fakes of them:
    // can the core be tested with no provider, no database and no SMS?
}
