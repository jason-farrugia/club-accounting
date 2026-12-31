using ClubAccounting.Api.Authorization;
using ClubAccounting.Application.Users;
using ClubAccounting.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ClubAccounting.Api.Users;

/// <summary>The photo of a user. An upload is the image itself as the request body.</summary>
public static class UserPhotoEndpoints
{
    private const string Url = "/api/users/{id:long}/photo";

    public static IEndpointRouteBuilder MapUserPhotos(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(Url, GetAsync).RequireAuthorization(AuthorizationPolicies.AdministratorOrSelf);
        endpoints.MapPut(Url, SetAsync).RequireAuthorization(AuthorizationPolicies.Administrator);
        endpoints.MapDelete(Url, RemoveAsync).RequireAuthorization(AuthorizationPolicies.Administrator);

        return endpoints;
    }

    private static async Task<Results<FileContentHttpResult, NotFound>> GetAsync(
        long id,
        HttpResponse response,
        GetUserPhotoHandler handler,
        CancellationToken cancellationToken)
    {
        var photo = await handler.HandleAsync(id, cancellationToken);

        if (photo is null)
        {
            return TypedResults.NotFound();
        }

        response.Headers.CacheControl = "no-store";
        response.Headers.XContentTypeOptions = "nosniff";

        return TypedResults.File(photo.Content, photo.ContentType);
    }

    private static async Task<Results<NoContent, ValidationProblem, NotFound>> SetAsync(
        long id,
        HttpRequest request,
        SetUserPhotoHandler handler,
        CancellationToken cancellationToken)
    {
        // A declared size over the limit is refused unread; otherwise at most one byte over the limit is read.
        if (request.ContentLength > UserPhoto.MaxBytes)
        {
            return Refused();
        }

        var buffer = new byte[UserPhoto.MaxBytes + 1];
        var length = await request.Body.ReadAtLeastAsync(buffer, buffer.Length, false, cancellationToken);

        return await handler.HandleAsync(id, buffer[..length], cancellationToken) switch
        {
            UserStatus.Success => TypedResults.NoContent(),
            UserStatus.NotFound => TypedResults.NotFound(),
            _ => Refused(),
        };
    }

    private static async Task<Results<NoContent, NotFound>> RemoveAsync(
        long id,
        RemoveUserPhotoHandler handler,
        CancellationToken cancellationToken)
    {
        return await handler.HandleAsync(id, cancellationToken) == UserStatus.Success
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }

    private static ValidationProblem Refused()
    {
        return TypedResults.ValidationProblem(new Dictionary<string, string[]>
        {
            [SetUserPhotoHandler.Field] = [SetUserPhotoHandler.Message],
        });
    }
}
