<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

interface PayRiver
{
    /** @return string the charge id. Throws PayRiverTimeout when no answer comes in time. */
    public function charge(ChargeRequest $request): string;
}
