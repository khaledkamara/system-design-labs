<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

final class Request
{
    /** @param array<string, string> $headers lower-case names */
    public function __construct(
        public readonly string $method,
        public readonly string $path,
        public readonly string $rawQuery = '',
        public readonly array $headers = [],
        public readonly mixed $body = null,
        public array $params = [],
    ) {
    }

    /** @return array<string, string> */
    public function query(): array
    {
        parse_str($this->rawQuery, $query);
        return array_map('strval', $query);
    }

    public function header(string $name, ?string $default = null): ?string
    {
        return $this->headers[strtolower($name)] ?? $default;
    }

    public static function fromGlobals(): self
    {
        $headers = [];
        foreach ($_SERVER as $key => $value) {
            if (str_starts_with($key, 'HTTP_')) {
                $headers[strtolower(str_replace('_', '-', substr($key, 5)))] = (string) $value;
            }
        }
        $raw = file_get_contents('php://input') ?: '';
        $body = $raw === '' ? null : (json_decode($raw, true) ?? $raw);
        return new self($_SERVER['REQUEST_METHOD'] ?? 'GET', parse_url($_SERVER['REQUEST_URI'] ?? '/', PHP_URL_PATH) ?: '/',
            $_SERVER['QUERY_STRING'] ?? '', $headers, $body);
    }
}
