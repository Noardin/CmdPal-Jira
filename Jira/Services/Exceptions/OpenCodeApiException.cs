using System;
using System.Net;

namespace Jira.Services.Exceptions;

internal sealed class OpenCodeApiException : Exception
{
    public OpenCodeApiException(string message)
        : base(message)
    {
    }

    public OpenCodeApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode? StatusCode { get; }
}
