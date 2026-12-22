"""Calls a WSGI app in-process, the way the tests need it. Not part of the lab."""

from __future__ import annotations

import io
import json
from dataclasses import dataclass
from typing import Any, Callable
from urllib.parse import urlsplit


@dataclass
class Result:
    status: int
    headers: dict[str, str]
    text: str

    def json(self) -> Any:
        return json.loads(self.text)


def call(app: Callable[..., Any], method: str, url: str, body: Any = None, headers: dict[str, str] | None = None) -> Result:
    parts = urlsplit(url)
    data = b"" if body is None else json.dumps(body).encode()
    environ = {
        "REQUEST_METHOD": method, "PATH_INFO": parts.path, "QUERY_STRING": parts.query,
        "CONTENT_LENGTH": str(len(data)), "CONTENT_TYPE": "application/json", "wsgi.input": io.BytesIO(data),
        "SERVER_NAME": "test", "SERVER_PORT": "80", "wsgi.url_scheme": "http",
    }
    for name, value in (headers or {}).items():
        environ["HTTP_" + name.upper().replace("-", "_")] = value
    captured: dict[str, Any] = {}

    def start_response(status: str, response_headers: list[tuple[str, str]]) -> None:
        captured["status"] = int(status.split()[0])
        captured["headers"] = dict(response_headers)

    chunks = app(environ, start_response)
    return Result(captured["status"], captured["headers"], b"".join(chunks).decode())
