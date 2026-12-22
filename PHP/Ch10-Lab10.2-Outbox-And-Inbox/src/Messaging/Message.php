<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Messaging;

/** What travels on the broker: an id that stays the same on every redelivery, a type and a JSON body. */
final class Message
{
    public function __construct(public readonly string $id, public readonly string $type, public readonly string $body)
    {
    }

    public static function for(object $payload, ?string $id = null): self
    {
        $type = (new \ReflectionClass($payload))->getShortName();
        return new self($id ?? bin2hex(random_bytes(16)), $type, (string) json_encode(get_object_vars($payload)));
    }

    /** @return array<string, mixed> */
    public function read(): array
    {
        return json_decode($this->body, true);
    }
}
