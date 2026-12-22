<?php

declare(strict_types=1);

namespace ClinicHub\Payments;

enum WebhookOutcome
{
    case Applied;
    case IgnoredRepeat;
    case RaisedForReview;
    case Rejected;
}
