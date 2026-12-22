<?php

// From the PHP folder: php -S localhost:5081 Ch03-Lab3.3-Cancel-Use-Case/public/index.php

declare(strict_types=1);

require __DIR__ . '/../../vendor/autoload.php';

\ClinicHub\Cancel\App::make()->handle(\ClinicHub\Cancel\Request::fromGlobals())->emit();
