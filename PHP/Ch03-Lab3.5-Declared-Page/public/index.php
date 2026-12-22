<?php

// From the PHP folder: php -S localhost:5082 Ch03-Lab3.5-Declared-Page/public/index.php

declare(strict_types=1);

require __DIR__ . '/../../vendor/autoload.php';

use Attritect\Http\CrudHttp;
use ClinicHub\Settings\App;

$app = App::make(__DIR__ . '/../settings-lab.db');
$headers = array_change_key_case(getallheaders() ?: [], CASE_LOWER);
$raw = file_get_contents('php://input') ?: '';
[$status, $payload] = $app->handle($_SERVER['REQUEST_METHOD'], $_SERVER['REQUEST_URI'], $raw === '' ? null : json_decode($raw, true), $headers);
http_response_code($status);
header('Content-Type: application/json');
echo $payload === null ? '' : json_encode($payload, JSON_UNESCAPED_UNICODE);
