"""The lab's rule for the core, as a test: it must not import SQL, HTTP or web code."""

import ast
from pathlib import Path

FORBIDDEN = ("sqlite3", "urllib", "http", "requests", "wsgiref", "clinichub_cancel.web", "clinichub_cancel.old_controller")


def test_the_core_imports_no_sql_http_or_web_code():
    core = Path(__file__).parent.parent / "clinichub_cancel" / "core"
    bad = []
    for file in core.rglob("*.py"):
        for node in ast.walk(ast.parse(file.read_text())):
            names = [a.name for a in node.names] if isinstance(node, ast.Import) else \
                    [node.module or ""] if isinstance(node, ast.ImportFrom) else []
            bad += [f"{file.name}: {n}" for n in names if n.split(".")[0] in FORBIDDEN or n in FORBIDDEN]
    assert not bad, "The core imports: " + ", ".join(bad)
