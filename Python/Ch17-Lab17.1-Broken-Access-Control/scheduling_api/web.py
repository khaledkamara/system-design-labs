"""Just enough web framework for the lab, with sign-in and roles the way web frameworks do them. Not for production.

"Authorization: Demo <userId>;<tenantId>;<role>" is a valid token: it stands in for real token validation."""

from __future__ import annotations

import json
import re
from dataclasses import dataclass, field
from typing import Any, Callable, Iterable
from urllib.parse import parse_qs


@dataclass(frozen=True)
class User:
    id: str
    tenant_id: int
    role: str


@dataclass
class Request:
    method: str
    path: str
    query: dict[str, str]
    user: User | None
    params: dict[str, str] = field(default_factory=dict)


@dataclass
class Response:
    status: int
    body: Any = None
    content_type: str = "application/json"


def read_token(header: str) -> User | None:
    if not header.startswith("Demo "):
        return None
    parts = header[5:].split(";")
    return User(parts[0], int(parts[1]), parts[2]) if len(parts) == 3 else None


@dataclass
class Route:
    method: str
    regex: re.Pattern[str]
    handler: Callable[[Request], Response]
    requires_sign_in: bool | None    # None: the route says nothing, so the router's default decides
    roles: tuple[str, ...]


class Router:
    def __init__(self, sign_in_required_by_default: bool = False) -> None:
        self.routes: list[Route] = []
        self.sign_in_required_by_default = sign_in_required_by_default

    def route(self, method: str, pattern: str, *, authorize: bool | None = None, roles: tuple[str, ...] = ()):
        """authorize=True is the framework's "signed in" attribute; roles=(...) also checks the role."""
        def register(handler):
            regex = re.compile("^" + re.sub(r"\{(\w+)\}", r"(?P<\1>[^/]+)", pattern) + "$")
            self.routes.append(Route(method, regex, handler, True if roles else authorize, roles))
            return handler
        return register

    def __call__(self, environ: dict[str, Any], start_response: Callable[..., Any]) -> Iterable[bytes]:
        path, method = environ.get("PATH_INFO", "/"), environ.get("REQUEST_METHOD", "GET")
        user = read_token(environ.get("HTTP_AUTHORIZATION", ""))
        for r in self.routes:
            match = r.regex.match(path)
            if not match or r.method != method:
                continue
            needs_sign_in = self.sign_in_required_by_default if r.requires_sign_in is None else r.requires_sign_in
            if needs_sign_in and user is None:
                return _send(start_response, Response(401, {"title": "Unauthorized"}))
            if r.roles and user is not None and user.role not in r.roles:
                return _send(start_response, Response(403, {"title": "Forbidden"}))
            query = {k: v[0] for k, v in parse_qs(environ.get("QUERY_STRING", "")).items()}
            return _send(start_response, r.handler(Request(method, path, query, user, match.groupdict())))
        return _send(start_response, Response(404, {"title": "Not Found"}))


def _send(start_response, response: Response) -> list[bytes]:
    data = response.body if isinstance(response.body, bytes) else json.dumps(response.body).encode()
    start_response(f"{response.status} X", [("Content-Type", response.content_type), ("Content-Length", str(len(data)))])
    return [data]
