<?php

declare(strict_types=1);

namespace ClinicHub\LabResults;

// The lab feature's own language. Ports are written in these types, never in a provider's or a database's.

enum ResultFlag: string
{
    case Normal = 'normal';
    case Low = 'low';
    case High = 'high';
    case Critical = 'critical';
}
