<?php

declare(strict_types=1);

namespace ClinicHub\Payments\Tests;

use ClinicHub\Payments\AttemptState;
use ClinicHub\Payments\PaymentsDb;
use ClinicHub\Payments\PayRiverSignature;
use ClinicHub\Payments\WebhookHandler;
use ClinicHub\Payments\WebhookOutcome;
use PHPUnit\Framework\TestCase;

/** Decision note 22's rules. These fail until the handler is written. */
final class WebhookHandlerTest extends TestCase
{
    private const SECRET = 'whsec_lab_only';
    private string $path;
    private PaymentsDb $db;
    private WebhookHandler $handler;

    protected function setUp(): void
    {
        $this->path = tempnam(sys_get_temp_dir(), 'payments');
        $this->db = new PaymentsDb($this->path);
        $this->db->create();
        $this->db->addAttempt('pa_1', AttemptState::Submitted);
        $this->handler = new WebhookHandler($this->db, self::SECRET);
    }

    protected function tearDown(): void
    {
        @unlink($this->path);
    }

    private function deliver(string $eventId, string $type, string $signWith = self::SECRET): WebhookOutcome
    {
        $body = json_encode(['id' => $eventId, 'type' => $type, 'attemptId' => 'pa_1']);
        return $this->handler->handle($body, PayRiverSignature::sign($body, $signWith));
    }

    public function testAnEventWithABadSignatureChangesNothing(): void
    {
        self::assertSame(WebhookOutcome::Rejected, $this->deliver('ev_1', 'charge.succeeded', 'not-the-secret'));
        self::assertSame(AttemptState::Submitted, $this->db->stateOf('pa_1'));
    }

    public function testASuccessMovesTheAttemptForward(): void
    {
        self::assertSame(WebhookOutcome::Applied, $this->deliver('ev_1', 'charge.succeeded'));
        self::assertSame(AttemptState::Succeeded, $this->db->stateOf('pa_1'));
    }

    public function testTheSameEventDeliveredTwiceIsHandledOnce(): void
    {
        $this->deliver('ev_1', 'charge.succeeded');
        self::assertSame(WebhookOutcome::IgnoredRepeat, $this->deliver('ev_1', 'charge.succeeded'));
        self::assertSame(AttemptState::Succeeded, $this->db->stateOf('pa_1'));
    }

    public function testARefundAfterASuccessIsApplied(): void
    {
        $this->deliver('ev_1', 'charge.succeeded');
        self::assertSame(WebhookOutcome::Applied, $this->deliver('ev_2', 'charge.refunded'));
        self::assertSame(AttemptState::Refunded, $this->db->stateOf('pa_1'));
    }

    public function testAnEventThatWouldMoveTheAttemptBackwardIsRaisedForReview(): void
    {
        $this->deliver('ev_1', 'charge.succeeded');
        $this->deliver('ev_2', 'charge.refunded');
        self::assertSame(WebhookOutcome::RaisedForReview, $this->deliver('ev_3', 'charge.succeeded'));
        self::assertSame(AttemptState::Refunded, $this->db->stateOf('pa_1'));
        self::assertSame(1, $this->db->reviewsFor('pa_1'));
    }
}
