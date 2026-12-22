"""Run it:  python -m clinichub_settings.app   (then GET http://localhost:5082/api/crud/pages)"""

from __future__ import annotations

from typing import Any

from attritect import CrudEngine, CrudEngineOptions, CrudUser, Predicate, SqliteStore
from attritect.http import wsgi_app

from .pages import PAGES


def demo_user(environ: dict[str, Any]) -> CrudUser:
    """DEMO SIGN-IN ONLY. X-Chain picks the clinic chain (1 = Nile Care, 2 = Rahma).
    X-Role: "manager" (default) may do everything; "receptionist" may only view settings."""
    chain = environ.get("HTTP_X_CHAIN", "1")
    role = environ.get("HTTP_X_ROLE", "manager")
    permissions = ["crud:*"] if role == "manager" else [f"crud:{p}:view" for p in ("clinics", "insurance", "rooms")]
    return CrudUser(f"demo-{role}", (), {"permission": permissions, "tenant": [chain]})


def make_app(db_path: str):
    store = SqliteStore(db_path)
    engine = (CrudEngine(store, CrudEngineOptions(multi_tenancy=True, tenant_property="chain_id"))
              .add_pages(*PAGES).verify())
    if not store.count("Clinic", Predicate.true()):
        for chain, name in ((1, "Nile Care Smouha"), (1, "Nile Care Dokki"), (2, "Rahma Heliopolis")):
            store.insert("Clinic", "id", {"chain_id": chain, "name": name})
    return wsgi_app(engine, resolve_user=demo_user)


if __name__ == "__main__":
    from wsgiref.simple_server import make_server

    with make_server("127.0.0.1", 5082, make_app("settings-lab.db")) as server:
        server.serve_forever()
