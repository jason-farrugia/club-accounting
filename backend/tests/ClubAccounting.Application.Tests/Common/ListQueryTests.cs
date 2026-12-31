using ClubAccounting.Application.Common;

namespace ClubAccounting.Application.Tests.Common;

public class ListQueryTests
{
    private static readonly string[] SortFields = ["code", "description"];

    [Fact]
    public void An_empty_request_gets_the_defaults()
    {
        var query = ListQuery.Create(new ListRequest(null, null, "  ", null, null), SortFields, out var errors);

        Assert.Empty(errors);
        Assert.Equal(new ListQuery(1, 10, null, "code", SortDirection.Ascending), query);
    }

    [Fact]
    public void Given_values_are_kept_and_the_search_is_trimmed()
    {
        var query = ListQuery.Create(new ListRequest("3", "100", " abc ", "description", "desc"), SortFields, out _);

        Assert.Equal(new ListQuery(3, 100, "abc", "description", SortDirection.Descending), query);
        Assert.Equal(200, query!.Offset);
    }

    [Fact]
    public void A_huge_page_does_not_overflow_the_offset()
    {
        var query = ListQuery.Create(new ListRequest("2147483647", "100", null, null, null), SortFields, out _);

        Assert.Equal(int.MaxValue, query!.Offset);
    }

    [Theory]
    [InlineData("0", null, null, null, "page")]
    [InlineData("x", null, null, null, "page")]
    [InlineData(null, "0", null, null, "pageSize")]
    [InlineData(null, "101", null, null, "pageSize")]
    [InlineData(null, null, "id", null, "sort")]
    [InlineData(null, null, "Code", null, "sort")]
    [InlineData(null, null, null, "up", "direction")]
    public void An_invalid_value_is_refused_by_field(
        string? page,
        string? pageSize,
        string? sort,
        string? direction,
        string field)
    {
        var query = ListQuery.Create(
            new ListRequest(page, pageSize, null, sort, direction),
            SortFields,
            out var errors);

        Assert.Null(query);
        Assert.Equal(field, Assert.Single(errors).Key);
    }
}
