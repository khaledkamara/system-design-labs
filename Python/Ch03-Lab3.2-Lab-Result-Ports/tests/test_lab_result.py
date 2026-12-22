from datetime import datetime, timezone
from uuid import uuid4

from lab_results.model import LabResult, ResultFlag, ResultLine


def test_a_result_with_any_flagged_line_is_abnormal():
    result = LabResult(uuid4(), 1, 7, 1, "NC-RAD-1001", datetime.now(timezone.utc),
                       (ResultLine("HB", "13.5", "g/dL", ResultFlag.NORMAL), ResultLine("K", "6.1", "mmol/L", ResultFlag.HIGH)))
    assert result.is_abnormal

# When your ports exist, try a use case test here with in-memory fakes of them:
# can the core be tested with no provider, no database and no SMS?
