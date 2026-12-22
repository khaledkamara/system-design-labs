<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

/** ClinicHub's public API for partner call centres (Lab 7.2, Part A). */
final class App
{
    public static function make(string $dbPath): Router
    {
        $store = new BookingStore($dbPath);
        $store->createTables();
        $router = new Router();

        // Not idempotent: every call makes a new booking, however many times the partner sends the same one.
        // The partner's software sends an Idempotency-Key header ($request->header('idempotency-key'));
        // nothing reads it yet.
        $router->add('POST', '/bookings', static function (Request $request) use ($store): Response {
            $body = is_array($request->body) ? $request->body : [];
            $id = $store->insert((int) $body['patientId'], (int) $body['slotId']);
            return new Response(201, ['id' => $id, 'patientId' => $body['patientId'], 'slotId' => $body['slotId'],
                'status' => 'Booked'], ['Location' => "/bookings/$id"]);
        });
        $router->add('GET', '/bookings', static fn (Request $r) => new Response(200, $store->forPatient((int) ($r->query()['patientId'] ?? 0))));
        return $router;
    }
}
