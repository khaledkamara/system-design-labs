<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

final class Response
{
    /** @param array<string, string> $headers */
    public function __construct(public readonly int $status, public readonly mixed $body = null, public array $headers = [])
    {
    }

    public function emit(): void
    {
        http_response_code($this->status);
        foreach ($this->headers as $name => $value) {
            header("$name: $value");
        }
        if ($this->body === null) {
            return;
        }
        if (is_string($this->body)) {
            header('Content-Type: text/plain; charset=utf-8');
            echo $this->body;
        } else {
            header('Content-Type: application/json');
            echo json_encode($this->body, JSON_UNESCAPED_UNICODE);
        }
    }
}
