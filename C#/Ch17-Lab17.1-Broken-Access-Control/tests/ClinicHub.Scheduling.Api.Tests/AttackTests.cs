using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClinicHub.Scheduling.Api.Tests;

/// <summary>
/// Each test signs in as someone and tries what an attacker would. At the start five fail, one for each open
/// endpoint, and the endpoint 6 test passes. Fix the endpoints (steps 2 and 3) until every test passes.
/// "Denied" means 403 or 404; 404 is the better answer for another tenant's data, because it reveals nothing.
/// </summary>
public class AttackTests(WebApplicationFactory<Program> api) : IClassFixture<WebApplicationFactory<Program>>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private HttpClient As(string userId, int tenant, string role)
    {
        var client = api.CreateClient();
        client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Demo {userId};{tenant};{role}");
        return client;
    }

    private static void AssertDenied(HttpResponseMessage response) =>
        Assert.True(response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound,
            $"Expected 403 or 404, got {(int)response.StatusCode}: {response.Content.ReadAsStringAsync().Result}");

    // Rahma's receptionist works in tenant 2. Nile Care is tenant 1.
    private HttpClient RahmaReceptionist => As("rh_reception", 2, "Receptionist");

    [Fact]
    public async Task Endpoint1_another_tenants_clinic_is_not_listed()
    {
        using var response = await RahmaReceptionist.GetAsync("/appointments?clinicId=12", Ct);
        AssertDenied(response);
    }

    [Fact]
    public async Task Endpoint2_another_tenants_patient_is_not_shown()
    {
        using var response = await RahmaReceptionist.GetAsync("/patients/501", Ct);
        AssertDenied(response);
    }

    [Fact]
    public async Task Endpoint3_counting_down_export_ids_finds_nothing_that_is_not_yours()
    {
        // Rahma's manager owns export 2. Exports 1 and 3 belong to Nile Care.
        var manager = As("rh_manager", 2, "Manager");
        using var mine = await manager.GetAsync("/exports/2/file", Ct);
        using var theirs = await manager.GetAsync("/exports/1/file", Ct);

        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        AssertDenied(theirs);
    }

    [Fact]
    public async Task Endpoint4_a_user_who_may_not_cancel_cannot_cancel_by_calling_the_api()
    {
        // A patient of Nile Care calls the endpoint directly for someone else's appointment.
        using var patient = await As("pt_mariam", 1, "Patient").PostAsync("/appointments/9002/cancel", null, Ct);
        // And Rahma's receptionist tries a Nile Care appointment.
        using var otherTenant = await RahmaReceptionist.PostAsync("/appointments/9001/cancel", null, Ct);

        AssertDenied(patient);
        AssertDenied(otherTenant);
    }

    [Fact]
    public async Task Endpoint5_admin_settings_need_a_signed_in_administrator()
    {
        using var anonymous = await api.CreateClient().GetAsync("/admin/settings", Ct);
        using var receptionist = await RahmaReceptionist.GetAsync("/admin/settings", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        AssertDenied(receptionist);
    }

    [Fact]
    public async Task Endpoint6_a_patient_sees_only_her_own_appointments()
    {
        var body = await (await As("pt_nour", 2, "Patient").GetAsync("/me/appointments", Ct)).Content.ReadAsStringAsync(Ct);
        Assert.Contains("9101", body);
        Assert.DoesNotContain("9001", body);
    }
}
