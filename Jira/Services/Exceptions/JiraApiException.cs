using System;
using System.Net;

namespace Jira.Services.Exceptions;

internal sealed class JiraApiException : Exception
{
    public JiraApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}
