using System.Globalization;

namespace ClubAccounting.Application.Common;

/// <summary>A validated list request. <see cref="Sort"/> is one of the record type's allowed fields.</summary>
public record ListQuery(int Page, int PageSize, string? Search, string Sort, SortDirection Direction)
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    /// <summary>The number of records before the page. Capped, so that a huge page number cannot overflow.</summary>
    public int Offset => (int)Math.Min((long)(Page - 1) * PageSize, int.MaxValue);

    /// <param name="sortFields">The allowed sort fields. The first is the default.</param>
    /// <param name="errors">The messages by field when the request is invalid, otherwise empty.</param>
    public static ListQuery? Create(
        ListRequest request,
        IReadOnlyList<string> sortFields,
        out IReadOnlyDictionary<string, string[]> errors)
    {
        var found = new Dictionary<string, string[]>();
        errors = found;

        var page = ParseNumber(request.Page, 1);

        if (page is null or < 1)
        {
            found["page"] = ["The page must be a number from 1."];
        }

        var pageSize = ParseNumber(request.PageSize, DefaultPageSize);

        if (pageSize is null or < 1 or > MaxPageSize)
        {
            found["pageSize"] = [$"The page size must be a number from 1 to {MaxPageSize}."];
        }

        var sort = string.IsNullOrEmpty(request.Sort) ? sortFields[0] : request.Sort;

        if (!sortFields.Contains(sort, StringComparer.Ordinal))
        {
            found["sort"] = [$"The sort field must be one of: {string.Join(", ", sortFields)}."];
        }

        SortDirection? direction = request.Direction switch
        {
            null or "" or "asc" => SortDirection.Ascending,
            "desc" => SortDirection.Descending,
            _ => null,
        };

        if (direction is null)
        {
            found["direction"] = ["The direction must be asc or desc."];
        }

        if (found.Count > 0)
        {
            return null;
        }

        var search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim();

        return new ListQuery(page!.Value, pageSize!.Value, search, sort, direction!.Value);
    }

    private static int? ParseNumber(string? value, int defaultValue)
    {
        if (string.IsNullOrEmpty(value))
        {
            return defaultValue;
        }

        return int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)
            ? number
            : null;
    }
}
