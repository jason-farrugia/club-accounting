using System.Diagnostics.CodeAnalysis;
using ClubAccounting.Domain.Helpers;

namespace ClubAccounting.Domain.Base;

public abstract class LookupEntity : BaseEntity, IComparable
{
    protected LookupEntity() { }

    [SetsRequiredMembers]
    protected LookupEntity(int id, string code, string description)
    {
        Id = id;
        Code = code;
        Description = description;
    }

    public required string Code { get; set; }

    public required string Description { get; set; }

    public override string ToString()
    {
        return Description;
    }

    public static IEnumerable<T> GetAll<T>() where T : LookupEntity, new()
    {
        return LookupHelper.GetStaticNonNullPropertyValues<T>(typeof(T));
    }

    public override bool Equals(object? obj)
    {
        if (obj is not LookupEntity otherValue)
        {
            return false;
        }

        var typeMatches = GetType() == obj.GetType();
        var valueMatches = StringComparer.OrdinalIgnoreCase.Equals(Code, otherValue.Code);

        return typeMatches && valueMatches;
    }

    public override int GetHashCode()
    {
        return StringComparer.OrdinalIgnoreCase.GetHashCode(Code);
    }

    public static T FromId<T>(int id) where T : LookupEntity, new()
    {
        return GetAll<T>()
            .SingleOrDefault(item => item.Id == id)
            ?? throw new InvalidOperationException($"{id} is not a known value for {nameof(Id)} in {typeof(T)}.");
    }

    public static T FromCode<T>(string code) where T : LookupEntity, new()
    {
        return GetAll<T>()
            .SingleOrDefault(item => item.Code.Equals(code, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"\"{code}\" is not a known value for {nameof(Code)} in {typeof(T)}.");
    }

    public static T FromDescription<T>(string description) where T : LookupEntity, new()
    {
        return GetAll<T>()
            .SingleOrDefault(item => item.Description.Equals(description, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"\"{description}\" is not a known value for {nameof(Description)} in {typeof(T)}.");
    }

    public int CompareTo(object? obj)
    {
        if (obj is not LookupEntity otherObject)
        {
            return 1; // CompareTo returns > 0 for null
        }

        return StringComparer.OrdinalIgnoreCase.Compare(Code, otherObject.Code);
    }

    public static bool operator ==(LookupEntity? left, LookupEntity? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return left.Equals(right);
    }

    public static bool operator !=(LookupEntity left, LookupEntity right)
    {
        return !(left == right);
    }

    public static bool operator <(LookupEntity? left, LookupEntity? right)
    {
        return left is null ? right is not null : left.CompareTo(right) < 0;
    }

    public static bool operator <=(LookupEntity? left, LookupEntity right)
    {
        return left is null || left.CompareTo(right) <= 0;
    }

    public static bool operator >(LookupEntity? left, LookupEntity right)
    {
        return left is not null && left.CompareTo(right) > 0;
    }

    public static bool operator >=(LookupEntity? left, LookupEntity? right)
    {
        return left is null ? right is null : left.CompareTo(right) >= 0;
    }
}
