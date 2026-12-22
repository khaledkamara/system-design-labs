"""The lab feature's own language. Ports are written in these types, never in a provider's or a database's."""

from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime
from enum import Enum
from uuid import UUID


class ResultFlag(Enum):
    NORMAL = "normal"
    LOW = "low"
    HIGH = "high"
    CRITICAL = "critical"


@dataclass(frozen=True)
class ResultLine:
    test_code: str
    value: str
    unit: str
    flag: ResultFlag


@dataclass(frozen=True)
class LabResult:
    """One set of results for one patient's lab order, whichever provider it came from."""
    id: UUID
    chain_id: int
    patient_id: int
    ordering_doctor_id: int
    provider_order_ref: str
    collected_at: datetime
    lines: tuple[ResultLine, ...]

    @property
    def is_abnormal(self) -> bool:
        return any(line.flag is not ResultFlag.NORMAL for line in self.lines)
