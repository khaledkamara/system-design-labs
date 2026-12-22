using System.Reflection;

namespace ClinicHub.Architecture.Tests;

/// <summary>
/// Finds which types a type depends on, through its fields, properties, constructors, methods and base types.
/// A small stand-in for a library such as NetArchTest or ArchUnitNET: it reads signatures, not method bodies.
/// </summary>
public static class Dependencies
{
    private const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                     BindingFlags.Static | BindingFlags.DeclaredOnly;

    public static IEnumerable<Type> Of(Type type)
    {
        var found = new HashSet<Type>();
        void Add(Type? t)
        {
            if (t == null) return;
            if (t.IsArray || t.IsByRef || t.IsPointer) { Add(t.GetElementType()); return; }
            if (t.IsGenericType) foreach (var arg in t.GetGenericArguments()) Add(arg);
            if (!t.IsGenericParameter && found.Add(t.IsGenericType ? t.GetGenericTypeDefinition() : t)) { }
        }

        Add(type.BaseType);
        foreach (var i in type.GetInterfaces()) Add(i);
        foreach (var f in type.GetFields(All)) Add(f.FieldType);
        foreach (var p in type.GetProperties(All)) Add(p.PropertyType);
        foreach (var c in type.GetConstructors(All)) foreach (var p in c.GetParameters()) Add(p.ParameterType);
        foreach (var m in type.GetMethods(All))
        {
            Add(m.ReturnType);
            foreach (var p in m.GetParameters()) Add(p.ParameterType);
        }
        found.Remove(type);
        return found;
    }

    /// <summary>A type name without the "ClinicHub." prefix, as the report prints it.</summary>
    public static string Short(Type t) => (t.FullName ?? t.Name).Replace("ClinicHub.", "");
}
