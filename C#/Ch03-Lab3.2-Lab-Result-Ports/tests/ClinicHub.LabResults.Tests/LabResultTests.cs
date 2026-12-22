using ClinicHub.LabResults.Core;

namespace ClinicHub.LabResults.Tests;

public class LabResultTests
{
    [Fact]
    public void A_result_with_any_flagged_line_is_abnormal()
    {
        var result = new LabResult(Guid.NewGuid(), 1, 7, 1, "NC-RAD-1001", DateTimeOffset.UtcNow,
            [new(new TestCode("HB"), "13.5", "g/dL", ResultFlag.Normal), new(new TestCode("K"), "6.1", "mmol/L", ResultFlag.High)]);

        Assert.True(result.IsAbnormal);
    }

    // When your ports exist, try a use case test here with in-memory fakes of them:
    // can the core be tested with no provider, no database and no SMS?
}
