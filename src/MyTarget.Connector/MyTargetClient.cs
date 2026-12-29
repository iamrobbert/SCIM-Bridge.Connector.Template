using System.Net;
using ScimBridge;

namespace MyTarget.Connector;

/// <summary>
/// Talks to the target system's API. Keep all HTTP details here and translate the target's failures into
/// ScimException, so Entra gets the right signal (404 not found, 409 duplicate, 429 back off).
/// </summary>
public sealed class MyTargetClient(HttpClient http)
{
    public HttpClient Http => http;

    public static ScimException ToScimError(HttpStatusCode status, string message) => status switch
    {
        HttpStatusCode.Conflict => ScimException.Uniqueness(message),
        HttpStatusCode.BadRequest => ScimException.InvalidValue(message),
        HttpStatusCode.NotFound => new ScimException(HttpStatusCode.NotFound, message),
        HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable => ScimException.TooManyRequests(message, retryAfter: null),
        _ => new ScimException(HttpStatusCode.BadGateway, $"MyTarget returned {(int)status}: {message}"),
    };
}
