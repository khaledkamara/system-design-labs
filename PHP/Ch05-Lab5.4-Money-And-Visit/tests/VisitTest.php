<?php

declare(strict_types=1);

namespace ClinicHub\Clinical\Tests;

use ClinicHub\Clinical\RuleBroken;
use ClinicHub\Clinical\Visit;
use ClinicHub\Clinical\VisitCompleted;
use ClinicHub\Clinical\VisitStatus;
use PHPUnit\Framework\TestCase;

/** Part C's invariants. These fail until the Visit aggregate is written. */
final class VisitTest extends TestCase
{
    private static function now(): \DateTimeImmutable
    {
        return new \DateTimeImmutable('2026-12-22T10:00:00+02:00');
    }

    private static function newVisit(): Visit
    {
        return new Visit(uniqid('v'), uniqid('a'), uniqid('p'), new \DateTimeImmutable('2026-12-22'));
    }

    public function testProceduresAreAddedWhileTheVisitIsOpen(): void
    {
        $visit = self::newVisit();
        $visit->addProcedure('97110');
        self::assertSame(['97110'], $visit->procedures());
    }

    public function testAVisitWithoutProceduresCannotBeCompleted(): void
    {
        $this->expectException(RuleBroken::class);
        self::newVisit()->complete(self::now());
    }

    public function testCompletingRecordsOneVisitCompletedEvent(): void
    {
        $visit = self::newVisit();
        $visit->addProcedure('97110');
        $visit->complete(self::now());
        self::assertSame(VisitStatus::Completed, $visit->status());
        $events = array_values(array_filter($visit->domainEvents(), static fn ($e) => $e instanceof VisitCompleted));
        self::assertCount(1, $events);
        self::assertSame($visit->id, $events[0]->visitId);
    }

    public function testACompletedVisitTakesNoNewProcedures(): void
    {
        $visit = self::newVisit();
        $visit->addProcedure('97110');
        $visit->complete(self::now());
        $this->expectException(RuleBroken::class);
        $visit->addProcedure('97124');
    }

    public function testACompletedVisitIsAmendedOnlyWithAReasonAndEachAmendmentIsKept(): void
    {
        $visit = self::newVisit();
        $visit->addProcedure('97110');
        $visit->complete(self::now());
        try {
            $visit->amend('97124', '  ', self::now());
            self::fail('An amendment without a reason was accepted');
        } catch (\InvalidArgumentException) {
        }
        $visit->amend('97124', 'Doctor added massage after review', self::now()->modify('+1 hour'));
        self::assertSame(['97110', '97124'], $visit->procedures());
        self::assertCount(1, $visit->amendments());
    }

    public function testProceduresCannotBeChangedFromOutside(): void
    {
        $visit = self::newVisit();
        $visit->addProcedure('97110');
        $list = $visit->procedures();
        $list[] = '99999';                       // a copy: PHP arrays are values
        self::assertSame(['97110'], $visit->procedures());
        self::assertFalse((new \ReflectionClass(Visit::class))->hasProperty('procedures')
            && (new \ReflectionProperty(Visit::class, 'procedures'))->isPublic(), 'procedures must not be a public property');
    }
}
