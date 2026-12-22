<?php

declare(strict_types=1);

namespace ClinicHub\Clinical;

/**
 * Part C. The Visit aggregate in the Clinical context. Its invariants: procedures are added only while the visit is
 * open; a visit is completed only if it has at least one procedure; a completed visit is amended only with a reason,
 * and every amendment is recorded; completing records VisitCompleted.
 * The methods below are a suggested shape: change them if your design needs to, and update the tests to match.
 * Throw RuleBroken when a rule is broken and \InvalidArgumentException for a bad argument.
 */
final class Visit
{
    public function __construct(
        public readonly string $id,
        public readonly string $appointmentId,
        public readonly string $patientId,
        public readonly \DateTimeImmutable $serviceDate,
    ) {
    }

    public function status(): VisitStatus
    {
        return VisitStatus::Open;
    }

    /** @return list<string> procedure codes */
    public function procedures(): array
    {
        throw new \LogicException('Lab 5.4 Part C: not written yet');
    }

    /** @return list<Amendment> */
    public function amendments(): array
    {
        throw new \LogicException('Lab 5.4 Part C: not written yet');
    }

    /** @return list<object> */
    public function domainEvents(): array
    {
        throw new \LogicException('Lab 5.4 Part C: not written yet');
    }

    public function addProcedure(string $code): void
    {
        throw new \LogicException('Lab 5.4 Part C: not written yet');
    }

    public function complete(\DateTimeImmutable $at): void
    {
        throw new \LogicException('Lab 5.4 Part C: not written yet');
    }

    public function amend(string $added, string $reason, \DateTimeImmutable $at): void
    {
        throw new \LogicException('Lab 5.4 Part C: not written yet');
    }
}
