from typing import Protocol
from uuid import UUID


class Notifications(Protocol):
    def send_reminder(self, appointment_id: UUID) -> None: ...
