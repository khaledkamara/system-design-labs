"""ClinicHub starter. Run it:  python -m clinichub.app   (then open http://localhost:5080)"""

from __future__ import annotations

import os
import sys
from typing import Any, Callable

from attritect import CrudUser
from attritect.http import wsgi_app

from . import db
from .bookings import BookingsController
from .settings import build_engine
from .sms import SmsProvider
from .tracing import HopTimer
from .web import Request, Response, Router


def demo_user(environ: dict[str, Any]) -> CrudUser:
    """DEMO SIGN-IN ONLY. X-Chain picks the clinic chain (1 = Nile Care, 2 = Rahma); every settings page is allowed.
    A real ClinicHub uses real sign-in; never ship this."""
    chain = environ.get("HTTP_X_CHAIN", "1")
    return CrudUser("demo", (), {"permission": ["crud:*"], "tenant": [chain]})


def make_app(db_path: str, sms: SmsProvider | None = None) -> Callable[..., Any]:
    db.create_and_seed(db_path)
    settings = wsgi_app(build_engine(db_path), resolve_user=demo_user)
    bookings = BookingsController(db_path, sms or SmsProvider())

    router = Router(fallback=settings)   # /api/crud/... goes to the settings screens

    def timed(handler: Callable[[Request, HopTimer], Response]) -> Callable[[Request], Response]:
        def run(request: Request) -> Response:
            hops = HopTimer()
            response = handler(request, hops)
            response.headers.append(("Server-Timing", hops.header()))
            print(hops.log_line(request.method, request.path), file=sys.stderr)
            return response
        return run

    router.add("POST", "/api/bookings", timed(bookings.book))
    router.add("POST", "/api/bookings/cancel/{id}", timed(bookings.cancel))
    router.add("GET", "/api/bookings", timed(bookings.list))
    router.add("GET", "/", lambda r: Response(200, 'ClinicHub starter. Try POST /api/bookings '
                                                   '{"sessionId":3,"patientId":1} or GET /api/crud/doctors.'))
    return router


if __name__ == "__main__":
    from wsgiref.simple_server import make_server

    port = int(os.environ.get("PORT", "5080"))
    with make_server("127.0.0.1", port, make_app(os.environ.get("CLINICHUB_DB", "clinichub.db"))) as server:
        print(f"ClinicHub on http://localhost:{port}")
        server.serve_forever()
