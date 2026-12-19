using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Beauo.Types.Primitives;

public interface ICodeDisplayable
{
    string Code { get; }
    string DisplayText { get; }
}

public abstract class SmartEnum<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TSelf>
    : ICodeDisplayable, IEquatable<TSelf>
    where TSelf : SmartEnum<TSelf>
{
    private static readonly Lazy<FrozenDictionary<string, TSelf>> ByCode = new(BuildLookup);

    protected SmartEnum(string code, string displayText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayText);

        Code = code.Trim();
        DisplayText = displayText;
    }

    public string Code { get; }
    public string DisplayText { get; }

    public static IReadOnlyCollection<TSelf> All => ByCode.Value.Values;

    public static bool TryFromCode(string? code, [NotNullWhen(true)] out TSelf? value)
    {
        if (!string.IsNullOrWhiteSpace(code) && ByCode.Value.TryGetValue(code.Trim(), out TSelf? match))
        {
            value = match;
            return true;
        }

        value = null;
        return false;
    }

    public static TSelf FromCode(string code)
        => TryFromCode(code, out TSelf? value)
            ? value
            : throw new ArgumentException($"Unknown {typeof(TSelf).Name} code '{code}'.", nameof(code));

    public bool Equals(TSelf? other)
        => other is not null && string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is TSelf other && Equals(other);

    public override int GetHashCode()
        => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

    public override string ToString() => DisplayText;

    public static bool operator ==(SmartEnum<TSelf>? left, SmartEnum<TSelf>? right) => Equals(left, right);

    public static bool operator !=(SmartEnum<TSelf>? left, SmartEnum<TSelf>? right) => !Equals(left, right);

    private static FrozenDictionary<string, TSelf> BuildLookup()
    {
        RuntimeHelpers.RunClassConstructor(typeof(TSelf).TypeHandle);

        var lookup = new Dictionary<string, TSelf>(StringComparer.OrdinalIgnoreCase);
        FieldInfo[] fields = typeof(TSelf).GetFields(
            BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);

        foreach (FieldInfo field in fields)
        {
            if (field.GetValue(null) is not TSelf instance)
            {
                continue;
            }

            if (!lookup.TryAdd(instance.Code, instance))
            {
                throw new InvalidOperationException(
                    $"Duplicate {typeof(TSelf).Name} code '{instance.Code}'.");
            }
        }

        return lookup.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}