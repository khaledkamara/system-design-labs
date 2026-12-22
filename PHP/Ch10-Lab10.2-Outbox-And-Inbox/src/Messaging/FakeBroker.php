<?php

declare(strict_types=1);

namespace ClinicHub\Outbox\Messaging;

/** A broker you can switch off, like the real one during its weekly restart. */
final class FakeBroker
{
    public bool $isDown = false;
    /** @var list<Message> */
    public array $published = [];

    public function publish(Message $message): void
    {
        if ($this->isDown) {
            throw new \RuntimeException('Broker unreachable');
        }
        $this->published[] = $message;
    }
}
