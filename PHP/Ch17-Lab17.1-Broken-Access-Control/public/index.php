<?php

// From the PHP folder: php -S localhost:5084 Ch17-Lab17.1-Broken-Access-Control/public/index.php

declare(strict_types=1);

require __DIR__ . '/../../vendor/autoload.php';

$response = \ClinicHub\Scheduling\App::make()->handle($_SERVER['REQUEST_METHOD'], $_SERVER['REQUEST_URI'],
    array_change_key_case(getallheaders() ?: [], CASE_LOWER));
http_response_code($response->status);
header('Content-Type: ' . $response->contentType);
echo is_string($response->body) ? $response->body : json_encode($response->body);
