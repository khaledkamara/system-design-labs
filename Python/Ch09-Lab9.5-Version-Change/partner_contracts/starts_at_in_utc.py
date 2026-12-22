"""Lab 9.5, Part A. Since version 2026-12-01 an appointment carries "startsAt" in UTC with an offset and a
"clinicTimeZone" (an IANA name such as "Africa/Cairo"). Partners pinned to 2026-11-01 expect "startTime": the
clinic's local time with no offset, such as "2026-12-23T10:30:00". Every other field stays as it is.
zoneinfo.ZoneInfo knows the time zones (pip install tzdata on Windows)."""

from __future__ import annotations

from datetime import date
from typing import Any


class StartsAtInUtc:
    introduced_in = date(2026, 12, 1)

    def downgrade(self, response: dict[str, Any]) -> dict[str, Any]:
        raise NotImplementedError("Lab 9.5 Part A: write the version change")
