<?php

declare(strict_types=1);

namespace ClinicHub\Payments;

/** The payment attempt states from the lab. */
enum AttemptState: string
{
    case Created = 'Created';
    case Submitted = 'Submitted';
    case Succeeded = 'Succeeded';
    case Failed = 'Failed';
    case Unknown = 'Unknown';
    case Refunded = 'Refunded';
}
