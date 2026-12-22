"""ClinicHub's architecture test from Book Chapter 4. On this pull request it fails with the report the workbook
prints in Lab 4.4 (in Python's names). Judge each line, fix the real violations, correct the test where it is
wrong, and add the test that would have caught October's rounding bug."""

from dependencies import class_dependencies, short
from modules import MODULES


def test_modules_only_depend_on_other_modules_contracts():
    pairs = class_dependencies()
    violations = []
    for module in MODULES:
        forbidden = [other.internal for other in MODULES if other is not module]
        for source, target in pairs:
            if source.startswith(module.package + ".") and any(target.startswith(f) for f in forbidden):
                violations.append(f"{short(source)} -> {short(target)}")

    assert not violations, "Modules_only_depend_on_other_modules_contracts FAILED\n" + \
        "\n".join(f"{i}. {v}" for i, v in enumerate(violations, 1))


# Step 4: add a test here that would have caught the October rounding bug before it happened.
