<?php

declare(strict_types=1);

namespace ClinicHub\PartnerApi;

final class Router
{
    /** @var list<array{string, string, callable(Request): Response}> */
    private array $routes = [];

    /** @param (callable(Request): ?Response)|null $fallback */
    public function __construct(private $fallback = null)
    {
    }

    /** @param callable(Request): Response $handler */
    public function add(string $method, string $pattern, callable $handler): void
    {
        $regex = '#^' . preg_replace('#\{(\w+)\}#', '(?P<$1>[^/]+)', $pattern) . '$#';
        $this->routes[] = [$method, $regex, $handler];
    }

    public function handle(Request $request): Response
    {
        foreach ($this->routes as [$method, $regex, $handler]) {
            if ($method === $request->method && preg_match($regex, $request->path, $m)) {
                $request->params = array_filter($m, 'is_string', ARRAY_FILTER_USE_KEY);
                return $handler($request);
            }
        }
        return ($this->fallback !== null ? ($this->fallback)($request) : null) ?? new Response(404, ['title' => 'Not Found']);
    }
}
