using ClinicHub.Billing.Contracts;

namespace ClinicHub.Architecture.Tests;

/// <summary>
/// ClinicHub's architecture test from Book Chapter 4. On this pull request it fails with the report the workbook
/// prints in Lab 4.4. Your job: judge each line, fix the real violations, correct the test where it is wrong,
/// and add the test that would have caught October's rounding bug.
/// </summary>
public class ArchitectureTests
{
    private static readonly Type[] AllTypes = typeof(IBilling).Assembly.GetTypes()
        .Where(t => !t.Name.StartsWith('<'))   // skip compiler-generated types
        .ToArray();

    [Fact]
    public void Modules_only_depend_on_other_modules_contracts()
    {
        var violations = new List<string>();
        foreach (var module in Modules.All)
        {
            var forbidden = Modules.All.Where(other => other != module).Select(other => other.InternalNamespace).ToArray();
            var types = AllTypes.Where(t => t.Namespace?.StartsWith(module.Namespace + ".", StringComparison.Ordinal) == true)
                                .OrderBy(t => t.FullName, StringComparer.Ordinal);

            foreach (var type in types)
                foreach (var used in Dependencies.Of(type).OrderBy(t => t.FullName, StringComparer.Ordinal))
                    if (forbidden.Any(ns => used.Namespace?.StartsWith(ns, StringComparison.Ordinal) == true))
                        violations.Add($"{Dependencies.Short(type)} -> {Dependencies.Short(used)}");
        }

        Assert.True(violations.Count == 0,
            "Modules_only_depend_on_other_modules_contracts FAILED" + Environment.NewLine +
            string.Join(Environment.NewLine, violations.Select((v, i) => $"{i + 1}. {v}")));
    }

    // Step 4: add a test here that would have caught the October rounding bug before it happened.
}
