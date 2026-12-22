import pytest

from clinichub_settings.app import make_app
from wsgi_client import call


class Settings:
    def __init__(self, app) -> None:
        self.app = app

    def as_(self, role: str, chain: int = 1):
        def send(method: str, url: str, body=None):
            return call(self.app, method, url, body, {"X-Chain": str(chain), "X-Role": role})
        return send


@pytest.fixture
def settings(tmp_path):
    return Settings(make_app(str(tmp_path / "settings.db")))
