"""Just enough web framework for the labs, on the standard library's WSGI. Not for production."""

from __future__ import annotations

import json
import re
from dataclasses import dataclass, field
from typing import Any, Callable, Iterable
from urllib.parse import parse_qs


@dataclass
class Request:
    method: str
    path: str
    query: dict[str, str]
    headers: dict[str, str]
    body: Any
    params: dict[str, str] = field(default_factory=dict)

    @staticmethod
    def from_environ(environ: dict[str, Any]) -> "Request":
        length = int(environ.get("CONTENT_LENGTH") or 0)
        raw = environ["wsgi.input"].read(length).decode("utf-8") if length else ""
        headers = {k[5:].replace("_", "-").lower(): v for k, v in environ.items() if k.startswith("HTTP_")}
        query = {k: v[0] for k, v in parse_qs(environ.get("QUERY_STRING", "")).items()}
        try:
            body = json.loads(raw) if raw.strip() else None
        except ValueError:
            body = raw
        return Request(environ.get("REQUEST_METHOD", "GET").upper(), environ.get("PATH_INFO", "/"), query, headers, body)


@dataclass
class Response:
    status: int
    body: Any = None
    headers: list[tuple[str, str]] = field(default_factory=list)


Handler = Callable[[Request], Response]


class Router:
    """Routes such as ("POST", "/api/bookings/cancel/{id}") to handlers. Unknown paths go to ``fallback``."""

    def __init__(self, fallback: Callable[..., Iterable[bytes]] | None = None) -> None:
        self.routes: list[tuple[str, re.Pattern[str], Handler]] = []
        self.fallback = fallback
        self.before: list[Callable[[Request], None]] = []
        self.after: list[Callable[[Request, Response], None]] = []

    def add(self, method: str, pattern: str, handler: Handler) -> None:
        regex = re.compile("^" + re.sub(r"\{(\w+)\}", r"(?P<\1>[^/]+)", pattern) + "$")
        self.routes.append((method, regex, handler))

    def __call__(self, environ: dict[str, Any], start_response: Callable[..., Any]) -> Iterable[bytes]:
        path = environ.get("PATH_INFO", "/")
        for method, regex, handler in self.routes:
            match = regex.match(path)
            if match and method == environ.get("REQUEST_METHOD", "GET").upper():
                request = Request.from_environ(environ)
                request.params = match.groupdict()
                for hook in self.before:
                    hook(request)
                response = handler(request)
                for hook in self.after:
                    hook(request, response)
                return send(start_response, response)
        if self.fallback is not None:
            return self.fallback(environ, start_response)
        return send(start_response, Response(404, {"title": "Not Found"}))


def send(start_response: Callable[..., Any], response: Response) -> list[bytes]:
    data = b"" if response.body is None else (
        response.body.encode() if isinstance(response.body, str) else json.dumps(response.body).encode())
    content_type = "text/plain; charset=utf-8" if isinstance(response.body, str) else "application/json"
    start_response(f"{response.status} X", [("Content-Type", content_type), ("Content-Length", str(len(data))),
                                             *response.headers])
    return [data]
