<?php

declare(strict_types=1);

namespace ClinicHub\Cancel;

final class App
{
    public static function make(): Router
    {
        OldBookingsController::createTables(getenv('CANCEL_LAB_DB') ?: 'cancel-lab.db');
        $router = new Router();
        $router->add('POST', '/bookings/cancel/{id}', (new OldBookingsController())->cancel(...));
        return $router;
    }
}
