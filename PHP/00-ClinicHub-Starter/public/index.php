<?php

// Run it from the PHP folder: php -S localhost:5080 00-ClinicHub-Starter/public/index.php

declare(strict_types=1);

require __DIR__ . '/../../vendor/autoload.php';

use ClinicHub\Starter\App;
use ClinicHub\Starter\Request;

App::make(getenv('CLINICHUB_DB') ?: __DIR__ . '/../clinichub.db')->handle(Request::fromGlobals())->emit();
