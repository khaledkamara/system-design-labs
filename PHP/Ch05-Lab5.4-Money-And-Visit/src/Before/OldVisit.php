<?php

declare(strict_types=1);

namespace ClinicHub\Clinical\Before;

// Part B: the first version of a visit (the workbook prints it in C#). Find at least four problems.
// elsewhere, in a controller:
//     $visit->procedures[] = new Procedure('97110');
//     $visit->status = 'Completed';
//     $entityManager->flush();

class OldVisit
{
    public string $id = '';
    public ?object $booking = null;   // the Scheduling booking
    public string $patientId = '';
    public string $status = 'Open';
    /** @var list<object> */
    public array $procedures = [];
    public float $totalPrice = 0.0;
    public ?\DateTime $serviceDate = null;
}
