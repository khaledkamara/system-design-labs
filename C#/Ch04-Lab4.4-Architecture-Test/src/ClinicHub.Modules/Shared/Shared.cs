namespace ClinicHub.Shared.Helpers
{
    /// <summary>Formats prices for patients. Used by more than one module (see October's rounding bug).</summary>
    public sealed class PriceFormatter
    {
        public string Format(decimal amount) => $"EGP {Math.Round(amount, 0, MidpointRounding.AwayFromZero):0}";
    }
}
