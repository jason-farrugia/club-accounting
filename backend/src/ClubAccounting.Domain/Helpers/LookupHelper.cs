using System.Reflection;
using Ardalis.GuardClauses;

namespace ClubAccounting.Domain.Helpers;

public static class LookupHelper
{
    /// <summary>
    /// Gets the values of all static fields of type <typeparamref name="TField"/>
    /// defined in the specified <paramref name="declaringType"/> type.
    /// </summary>
    /// <remarks>
    /// By default, only <i>public</i> static fields are included,
    /// but this may be changed through the <paramref name="includeNonPublic"/> parameter.
    /// </remarks>
    public static IReadOnlyCollection<TField?> GetStaticFieldValues<TField>(Type declaringType, bool includeNonPublic = false)
    {
        Guard.Against.Null(declaringType);

        var bindingFlags = GetBindingFlags(includeNonPublic);

        return declaringType.GetFields(bindingFlags)
            .Where(f => typeof(TField).IsAssignableFrom(f.FieldType))
            .Select(f => (TField?)f.GetValue(null))
            .AsIReadOnlyCollection();
    }

    /// <summary>
    /// Gets the values of all static fields of type <typeparamref name="TField"/>
    /// defined in the specified <paramref name="declaringType"/> type,
    /// excluding any null values.
    /// </summary>
    /// <remarks>
    /// By default, only <i>public</i> static fields are included,
    /// but this may be changed through the <paramref name="includeNonPublic"/> parameter.
    /// </remarks>
    public static IReadOnlyCollection<TField> GetStaticNonNullFieldValues<TField>(Type declaringType, bool includeNonPublic = false)
    {
        Guard.Against.Null(declaringType);

        return GetStaticFieldValues<TField>(declaringType, includeNonPublic)
            .Where(x => x is not null)
            .Cast<TField>()
            .AsIReadOnlyCollection();
    }

    /// <summary>
    /// Gets the values of all static properties of type <typeparamref name="TProperty"/>
    /// defined in the specified <paramref name="declaringType"/> type.
    /// </summary>
    /// <remarks>
    /// By default, only <i>public</i> static properties are included,
    /// but this may be changed through the <paramref name="includeNonPublic"/> parameter.
    /// </remarks>
    public static IReadOnlyCollection<TProperty?> GetStaticPropertyValues<TProperty>(Type declaringType, bool includeNonPublic = false)
    {
        Guard.Against.Null(declaringType);

        var bindingFlags = GetBindingFlags(includeNonPublic);

        return declaringType.GetProperties(bindingFlags)
            .Where(p => typeof(TProperty).IsAssignableFrom(p.PropertyType) && p.CanRead)
            .Select(p => (TProperty?)p.GetValue(null))
            .AsIReadOnlyCollection();
    }

    /// <summary>
    /// Gets the values of all static properties of type <typeparamref name="TProperty"/>
    /// defined in the specified <paramref name="declaringType"/> type,
    /// excluding any null values.
    /// </summary>
    /// <remarks>
    /// By default, only <i>public</i> static properties are included,
    /// but this may be changed through the <paramref name="includeNonPublic"/> parameter.
    /// </remarks>
    public static IReadOnlyCollection<TProperty> GetStaticNonNullPropertyValues<TProperty>(Type declaringType, bool includeNonPublic = false)
    {
        Guard.Against.Null(declaringType);

        return GetStaticPropertyValues<TProperty>(declaringType, includeNonPublic)
            .Where(x => x is not null)
            .Cast<TProperty>()
            .AsIReadOnlyCollection();
    }

    /// <summary>
    /// Gets the values of all static fields and properties of type <typeparamref name="TMember"/>
    /// defined in the specified <paramref name="declaringType"/> type.
    /// </summary>
    /// <remarks>
    /// By default, only <i>public</i> static fields and properties are included,
    /// but this may be changed through the <paramref name="includeNonPublic"/> parameter.
    /// </remarks>
    public static IReadOnlyCollection<TMember?> GetStaticFieldAndPropertyValues<TMember>(Type declaringType, bool includeNonPublic = false)
    {
        Guard.Against.Null(declaringType);

        var fieldValues = GetStaticFieldValues<TMember>(declaringType, includeNonPublic);
        var propertyValues = GetStaticPropertyValues<TMember>(declaringType, includeNonPublic);
        return fieldValues.Concat(propertyValues).AsIReadOnlyCollection();
    }

    /// <summary>
    /// Gets the values of all static fields and properties of type <typeparamref name="TMember"/>
    /// defined in the specified <paramref name="declaringType"/> type,
    /// excluding any null values.
    /// </summary>
    /// <remarks>
    /// By default, only <i>public</i> static fields and properties are included,
    /// but this may be changed through the <paramref name="includeNonPublic"/> parameter.
    /// </remarks>
    public static IReadOnlyCollection<TMember> GetStaticNonNullFieldAndPropertyValues<TMember>(Type declaringType, bool includeNonPublic = false)
    {
        Guard.Against.Null(declaringType);

        return GetStaticFieldAndPropertyValues<TMember>(declaringType, includeNonPublic)
            .Where(x => x is not null)
            .Cast<TMember>()
            .AsIReadOnlyCollection();
    }

    private static BindingFlags GetBindingFlags(bool includeNonPublic)
    {
        var bindingFlags = BindingFlags.Static | BindingFlags.Public;

        if (includeNonPublic)
        {
#pragma warning disable S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
            bindingFlags |= BindingFlags.NonPublic;
#pragma warning restore S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
        }

        return bindingFlags;
    }
}
