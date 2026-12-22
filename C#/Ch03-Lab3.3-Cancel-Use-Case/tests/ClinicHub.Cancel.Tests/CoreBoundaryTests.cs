using System.Reflection;
using ClinicHub.Cancel.Core;

namespace ClinicHub.Cancel.Tests;

/// <summary>The lab's rule for the core, as a test: it must not reference SQL, HttpClient or ASP.NET Core.</summary>
public class CoreBoundaryTests
{
    private static readonly string[] Forbidden = ["Microsoft.Data", "System.Data", "Dapper", "System.Net.Http", "Microsoft.AspNetCore"];

    [Fact]
    public void The_core_references_no_sql_http_or_aspnetcore()
    {
        var core = typeof(CoreAssembly).Assembly;
        var references = core.GetReferencedAssemblies().Select(a => a.Name ?? "");
        var usedTypes = core.GetTypes()
            .SelectMany(t => t.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                          BindingFlags.Static | BindingFlags.DeclaredOnly))
            .SelectMany(TypesUsedBy)
            .Select(t => t.Namespace ?? "");

        var bad = references.Concat(usedTypes).Where(n => Forbidden.Any(f => n.StartsWith(f, StringComparison.Ordinal)))
            .Distinct().ToList();
        Assert.True(bad.Count == 0, "The core depends on: " + string.Join(", ", bad));
    }

    private static IEnumerable<Type> TypesUsedBy(MemberInfo member) => member switch
    {
        FieldInfo f => [f.FieldType],
        PropertyInfo p => [p.PropertyType],
        MethodInfo m => m.GetParameters().Select(x => x.ParameterType).Append(m.ReturnType),
        ConstructorInfo c => c.GetParameters().Select(x => x.ParameterType),
        _ => [],
    };
}
