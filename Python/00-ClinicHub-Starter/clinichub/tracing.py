"""Times each hop of a request and returns them in the Server-Timing header (Lab 1.1)."""

from __future__ import annotations

import time
from contextlib import contextmanager
from typing import Iterator


class HopTimer:
    def __init__(self) -> None:
        self.hops: list[tuple[str, float]] = []
        self.started = time.perf_counter()

    @contextmanager
    def hop(self, name: str) -> Iterator[None]:
        start = time.perf_counter()
        try:
            yield
        finally:
            self.hops.append((name, (time.perf_counter() - start) * 1000))

    def header(self) -> str:
        parts = [f'hop{i + 1};desc="{name}";dur={ms:.1f}' for i, (name, ms) in enumerate(self.hops)]
        parts.append(f"total;dur={(time.perf_counter() - self.started) * 1000:.1f}")
        return ", ".join(parts)

    def log_line(self, method: str, path: str) -> str:
        return f"{method} {path}: " + " | ".join(f"{name} {ms:.0f} ms" for name, ms in self.hops)
