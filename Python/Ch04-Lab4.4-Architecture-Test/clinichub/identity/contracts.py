from typing import Protocol


class CurrentUser(Protocol):
    user_id: str
    chain_id: int

    def has_permission(self, permission: str) -> bool: ...
