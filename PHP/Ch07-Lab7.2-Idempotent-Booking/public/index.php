<?php

// From the PHP folder: php -S localhost:5083 Ch07-Lab7.2-Idempotent-Booking/public/index.php

declare(strict_types=1);

require __DIR__ . '/../../vendor/autoload.php';

\ClinicHub\PartnerApi\App::make(__DIR__ . '/../partner-api.db')->handle(\ClinicHub\PartnerApi\Request::fromGlobals())->emit();
