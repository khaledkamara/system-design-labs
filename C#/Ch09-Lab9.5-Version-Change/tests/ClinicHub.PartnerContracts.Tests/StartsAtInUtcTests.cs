using System.Text.Json.Nodes;

namespace ClinicHub.PartnerContracts.Tests;

/// <summary>Part A. The first three fail until StartsAtInUtc is written.</summary>
public class StartsAtInUtcTests
{
    private static readonly VersionPipeline Api = new([new StartsAtInUtc()]);

    private static JsonObject Current(string startsAt, string zone) => new()
    {
        ["id"] = "apt_9001",
        ["status"] = "Booked",
        ["clinicName"] = "Nile Care Smouha",
        ["startsAt"] = startsAt,
        ["clinicTimeZone"] = zone,
    };

    [Fact]
    public void An_old_partner_gets_local_clinic_time_without_an_offset()
    {
        var old = Api.ForPartner(Current("2026-12-23T08:30:00+00:00", "Africa/Cairo"), new DateOnly(2026, 11, 1));

        Assert.Equal("2026-12-23T10:30:00", (string?)old["startTime"]);
        Assert.False(old.ContainsKey("startsAt"));
    }

    [Fact]
    public void Each_clinic_uses_its_own_time_zone()
    {
        var old = Api.ForPartner(Current("2026-12-23T08:30:00+00:00", "Asia/Riyadh"), new DateOnly(2026, 11, 1));
        Assert.Equal("2026-12-23T11:30:00", (string?)old["startTime"]);
    }

    [Fact]
    public void Other_fields_are_left_alone()
    {
        var old = Api.ForPartner(Current("2026-12-23T08:30:00+00:00", "Africa/Cairo"), new DateOnly(2026, 11, 1));

        Assert.Equal("apt_9001", (string?)old["id"]);
        Assert.Equal("Booked", (string?)old["status"]);
        Assert.Equal("Nile Care Smouha", (string?)old["clinicName"]);
    }

    [Fact]
    public void A_partner_on_the_current_version_gets_the_current_shape()
    {
        var current = Api.ForPartner(Current("2026-12-23T08:30:00+00:00", "Africa/Cairo"), new DateOnly(2026, 12, 1));
        Assert.Equal("2026-12-23T08:30:00+00:00", (string?)current["startsAt"]);
    }
}
