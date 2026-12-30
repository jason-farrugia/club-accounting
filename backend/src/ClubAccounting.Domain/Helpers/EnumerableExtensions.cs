using System.Collections.ObjectModel;

namespace ClubAccounting.Domain.Helpers;

/// <summary>
/// Extension methods for <see cref="IEnumerable{T}"/>.
/// </summary>
internal static class EnumerableExtensions
{
    /// <summary>
    /// Returns the sequence as an <see cref="IReadOnlyCollection{T}"/>.
    /// If it already is one, it is returned as it is. Otherwise it is copied into a new read-only collection.
    /// </summary>
    public static IReadOnlyCollection<T> AsIReadOnlyCollection<T>(this IEnumerable<T> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source as IReadOnlyCollection<T> ?? new ReadOnlyCollection<T>(source.ToList());
    }
}
