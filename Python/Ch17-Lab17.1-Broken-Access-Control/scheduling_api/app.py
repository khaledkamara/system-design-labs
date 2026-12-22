"""The six endpoints from workbook Lab 17.1, numbered as in the lab. Every one validates the token.
Run it:  python -m scheduling_api.app"""

from __future__ import annotations

from .data import Store
from .web import Request, Response, Router


def make_app(store: Store | None = None) -> Router:
    store = store or Store()
    app = Router(sign_in_required_by_default=False)   # step 3 is about this line

    # 1. Returns the appointments of a clinic.
    @app.route("GET", "/appointments", authorize=True)
    def appointments_of_clinic(r: Request) -> Response:
        return Response(200, [a for a in store.appointments if a["clinicId"] == int(r.query.get("clinicId", 0))])

    # 2. Returns a patient's profile. Checks the role.
    @app.route("GET", "/patients/{id}", roles=("Receptionist", "Doctor"))
    def patient(r: Request) -> Response:
        p = next((p for p in store.patients if p["id"] == int(r.params["id"])), None)
        return Response(200, p) if p else Response(404, {"title": "Not Found"})

    # 3. Returns a finished report file. Export ids are sequential.
    @app.route("GET", "/exports/{id}/file", authorize=True)
    def export_file(r: Request) -> Response:
        e = next((e for e in store.exports if e["id"] == int(r.params["id"])), None)
        return Response(200, e["content"].encode(), "text/csv") if e else Response(404, {"title": "Not Found"})

    # 4. Cancels an appointment. The front end hides the button from users who may not cancel.
    @app.route("POST", "/appointments/{id}/cancel", authorize=True)
    def cancel(r: Request) -> Response:
        a = next((a for a in store.appointments if a["id"] == int(r.params["id"])), None)
        if a is None:
            return Response(404, {"title": "Not Found"})
        a["status"] = "Cancelled"
        return Response(200, {"id": a["id"], "status": a["status"]})

    # 5. The developer forgot the authorisation attribute.
    @app.route("GET", "/admin/settings")
    def admin_settings(r: Request) -> Response:
        return Response(200, store.admin_settings)

    # 6. The signed-in patient's own appointments, using the user id in the token.
    @app.route("GET", "/me/appointments", authorize=True)
    def my_appointments(r: Request) -> Response:
        me = next((p for p in store.patients if p["userId"] == r.user.id and p["tenantId"] == r.user.tenant_id), None)
        return Response(200, [a for a in store.appointments if me and a["patientId"] == me["id"]])

    return app


if __name__ == "__main__":
    from wsgiref.simple_server import make_server

    with make_server("127.0.0.1", 5084, make_app()) as server:
        server.serve_forever()
