"""How PayRiver (an invented provider) signs webhooks: an HMAC-SHA256 of the raw body with a secret shared with
ClinicHub, sent as "PayRiver-Signature: sha256=<hex>". Real providers work much the same way."""

import hashlib
import hmac


def sign(body: str, secret: str) -> str:
    return "sha256=" + hmac.new(secret.encode(), body.encode(), hashlib.sha256).hexdigest()
