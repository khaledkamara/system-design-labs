namespace ClinicHub.LabResults.Core;

// The lab feature's own language. Ports are written in these types, never in a provider's or a database's.

public enum ResultFlag { Normal, Low, High, Critical }

public sealed record TestCode(string Value)
{
    public override string ToString() => Value;
}

public sealed record ResultLine(TestCode Test, string Value, string Unit, ResultFlag Flag);

/// <summary>One set of results for one patient's lab order, whichever provider it came from.</summary>
public sealed record LabResult(
    Guid Id,
    int ChainId,
    int PatientId,
    int OrderingDoctorId,
    string ProviderOrderRef,
    DateTimeOffset CollectedAt,
    IReadOnlyList<ResultLine> Lines)
{
    public bool IsAbnormal => Lines.Any(l => l.Flag != ResultFlag.Normal);
}
