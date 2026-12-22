<?php

declare(strict_types=1);

namespace ClinicHub\Scheduling;

/** Just enough web framework for the lab, with sign-in and roles the way web frameworks do them. Not for production. */
final class Router
{
    /** @var list<array{method: string, regex: string, handler: callable(Request): Response, signIn: ?bool, roles: list<string>}> */
    private array $routes = [];

    public function __construct(private bool $signInRequiredByDefault = false)
    {
    }

    /**
     * $authorize: true is the framework's "signed in" attribute; null means the route says nothing, so the router's
     * default decides. $roles also checks the role.
     *
     * @param callable(Request): Response $handler @param list<string> $roles
     */
    public function add(string $method, string $pattern, callable $handler, ?bool $authorize = null, array $roles = []): void
    {
        $regex = '#^' . preg_replace('#\{(\w+)\}#', '(?P<$1>[^/]+)', $pattern) . '$#';
        $this->routes[] = ['method' => $method, 'regex' => $regex, 'handler' => $handler,
                           'signIn' => $roles ? true : $authorize, 'roles' => $roles];
    }

    /** @param array<string, string> $headers lower-case names */
    public function handle(string $method, string $url, array $headers = []): Response
    {
        $path = (string) parse_url($url, PHP_URL_PATH);
        parse_str((string) parse_url($url, PHP_URL_QUERY), $query);
        $user = User::fromToken($headers['authorization'] ?? '');
        foreach ($this->routes as $r) {
            if ($r['method'] !== $method || !preg_match($r['regex'], $path, $m)) {
                continue;
            }
            $needsSignIn = $r['signIn'] ?? $this->signInRequiredByDefault;
            if ($needsSignIn && $user === null) {
                return new Response(401, ['title' => 'Unauthorized']);
            }
            if ($r['roles'] && $user !== null && !in_array($user->role, $r['roles'], true)) {
                return new Response(403, ['title' => 'Forbidden']);
            }
            return ($r['handler'])(new Request($method, $path, array_map('strval', $query), $user,
                array_filter($m, 'is_string', ARRAY_FILTER_USE_KEY)));
        }
        return new Response(404, ['title' => 'Not Found']);
    }
}
