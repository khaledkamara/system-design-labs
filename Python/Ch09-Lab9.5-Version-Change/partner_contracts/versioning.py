"""One change to the partner API's response, and how to undo it for partners pinned to an older version. The API
always builds the current response, then runs it back through every change newer than the partner's pin."""

from __future__ import annotations

import copy
from datetime import date
from typing import Any, Protocol


class VersionChange(Protocol):
    introduced_in: date

    def downgrade(self, response: dict[str, Any]) -> dict[str, Any]:
        """Turns a response in the new shape into the shape the version before this one returned."""
        ...


class VersionPipeline:
    def __init__(self, changes: list[VersionChange]) -> None:
        self._newest_first = sorted(changes, key=lambda c: c.introduced_in, reverse=True)

    def for_partner(self, current: dict[str, Any], pinned_version: date) -> dict[str, Any]:
        response = copy.deepcopy(current)
        for change in self._newest_first:
            if change.introduced_in > pinned_version:
                response = change.downgrade(response)
        return response
