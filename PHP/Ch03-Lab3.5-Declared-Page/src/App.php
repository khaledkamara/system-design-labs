<?php

declare(strict_types=1);

namespace ClinicHub\Settings;

use Attritect\CrudEngine;
use Attritect\CrudEngineOptions;
use Attritect\Http\CrudHttp;
use Attritect\Predicate;
use Attritect\Security\CrudUser;
use Attritect\Security\TenantContext;
use Attritect\Store\PdoStore;

final class App
{
    /**
     * DEMO SIGN-IN ONLY. X-Chain picks the clinic chain (1 = Nile Care, 2 = Rahma).
     * X-Role: "manager" (default) may do everything; "receptionist" may only view settings.
     *
     * @param array<string, string> $headers lower-case names
     */
    public static function demoUser(array $headers): CrudUser
    {
        $role = $headers['x-role'] ?? 'manager';
        $permissions = $role === 'manager' ? ['crud:*'] : array_map(static fn ($p) => "crud:$p:view", ['clinics', 'insurance', 'rooms']);
        return new CrudUser("demo-$role", [], ['permission' => $permissions, 'tenant' => [$headers['x-chain'] ?? '1']]);
    }

    public function __construct(private CrudEngine $engine)
    {
    }

    public static function make(string $dbPath): self
    {
        $store = PdoStore::sqlite($dbPath);
        $engine = (new CrudEngine($store, new CrudEngineOptions(multiTenancy: true, tenantProperty: 'chainId')))
            ->addPages(...Pages::all())->verify();
        if ($store->count('Clinic', Predicate::true()) === 0) {
            foreach ([[1, 'Nile Care Smouha'], [1, 'Nile Care Dokki'], [2, 'Rahma Heliopolis']] as [$chain, $name]) {
                $store->insert('Clinic', 'id', ['chainId' => $chain, 'name' => $name]);
            }
        }
        return new self($engine);
    }

    /**
     * @param array<string, string> $headers
     * @return array{0: int, 1: mixed} status and JSON body as plain arrays
     */
    public function handle(string $method, string $url, mixed $body = null, array $headers = []): array
    {
        $path = (string) parse_url($url, PHP_URL_PATH);
        $user = self::demoUser($headers);
        [$status, $payload] = CrudHttp::handle($this->engine->session($user, TenantContext::resolve($user, null)), $method,
            substr($path, strlen('/api/crud')), CrudHttp::parseQuery((string) parse_url($url, PHP_URL_QUERY)), $body);
        return [$status, $payload === null ? null : json_decode((string) json_encode($payload), true)];
    }
}
