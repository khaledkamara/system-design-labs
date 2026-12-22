"""Finds which imported names each class uses, by reading the source (a small stand-in for import-linter or
pytestarch). Returns pairs such as ("clinichub.billing.internal.ClaimCalculator",
"clinichub.scheduling.internal.VisitLengthRules")."""

from __future__ import annotations

import ast
from pathlib import Path

ROOT = Path(__file__).parent.parent


def class_dependencies() -> list[tuple[str, str]]:
    pairs = []
    for file in sorted((ROOT / "clinichub").rglob("*.py")):
        module = ".".join(file.relative_to(ROOT).with_suffix("").parts)
        tree = ast.parse(file.read_text())
        imported = {alias.asname or alias.name: f"{node.module}.{alias.name}"
                    for node in ast.walk(tree) if isinstance(node, ast.ImportFrom) and node.module
                    for alias in node.names}
        for cls in [n for n in tree.body if isinstance(n, ast.ClassDef)]:
            used = {n.id for n in ast.walk(cls) if isinstance(n, ast.Name)}
            pairs += [(f"{module}.{cls.name}", imported[name]) for name in sorted(used) if name in imported]
    return pairs


def short(name: str) -> str:
    return name.removeprefix("clinichub.")
