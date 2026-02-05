using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Jira.Helpers;
using Jira.Services.Models;

namespace Jira.Services;

internal sealed class JiraApiClient : IJiraApiClient
{
    private static readonly string[] IssueFields = new[] { "summary", "project", "status", "assignee", "priority" };
    private static string IssueFieldsCsv = IssueFields.Aggregate((acc, field) => acc + "," + field);
    private static readonly string[] IssueDetailFields = new[] { "summary", "project", "status", "assignee", "description", "priority" };
    private static string IssueDetailFieldsCsv = IssueDetailFields.Aggregate((acc, field) => acc + "," + field);
    private readonly HttpClient _httpClient;
    private readonly ISettingsOptions _settings;

    public JiraApiClient(HttpClient httpClient, ISettingsOptions settings)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<IReadOnlyList<JiraProject>> GetProjectsAsync(int startAt = 0, int maxResults = 50, CancellationToken cancellationToken = default)
    {
        return await GetArrayAsync(
            $"rest/api/3/project/search?startAt={startAt}&maxResults={maxResults}",
            "values",
            ParseProject,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<JiraProject?> GetProjectAsync(string projectIdOrKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(projectIdOrKey))
        {
            throw new ArgumentException("Project id or key is required.", nameof(projectIdOrKey));
        }

        return await GetAsync(
            $"rest/api/3/project/{Uri.EscapeDataString(projectIdOrKey)}",
            ParseProject,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<JiraIssue>> SearchIssuesAsync(string jql, int maxResults = 50, string? nextPageToken = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(jql))
        {
            throw new ArgumentException("JQL is required.", nameof(jql));
        }

        var payload = new
        {
            jql,
            maxResults,
            nextPageToken,
            fields = IssueFields,
        };

        return await PostArrayAsync(
            "rest/api/3/search/jql",
            payload,
            "issues",
            ParseIssue,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueIdOrKey))
        {
            throw new ArgumentException("Issue id or key is required.", nameof(issueIdOrKey));
        }

        return await GetAsync(
            $"rest/api/3/issue/{Uri.EscapeDataString(issueIdOrKey)}?fields={IssueDetailFieldsCsv}",
            ParseIssue,
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<JiraIssue?> GetIssueAsync(string issueIdOrKey, string[] fields, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(issueIdOrKey))
        {
            throw new ArgumentException("Issue id or key is required.", nameof(issueIdOrKey));
        }

        string fieldsCSV = fields.Aggregate((acc, field) => acc + "," + field);

        return await GetAsync(
            $"rest/api/3/issue/{Uri.EscapeDataString(issueIdOrKey)}?fields={fieldsCSV}",
            ParseIssue,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<T> GetAsync<T>(string relativePath, Func<JsonElement, T> parse, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, BuildApiUri(relativePath));
        using var document = await SendForJsonAsync(request, cancellationToken).ConfigureAwait(false);
        return parse(document.RootElement);
    }

    private async Task<IReadOnlyList<T>> GetArrayAsync<T>(string relativePath, string arrayProperty, Func<JsonElement, T> parse, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, BuildApiUri(relativePath));
        using var document = await SendForJsonAsync(request, cancellationToken).ConfigureAwait(false);
        return ParseArray(document.RootElement, arrayProperty, parse);
    }

    private async Task<IReadOnlyList<T>> PostArrayAsync<T>(string relativePath, object payload, string arrayProperty, Func<JsonElement, T> parse, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, BuildApiUri(relativePath))
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json"),
        };

        using var document = await SendForJsonAsync(request, cancellationToken).ConfigureAwait(false);
        return ParseArray(document.RootElement, arrayProperty, parse);
    }

    private static IReadOnlyList<T> ParseArray<T>(JsonElement root, string arrayProperty, Func<JsonElement, T> parse)
    {
        if (!root.TryGetProperty(arrayProperty, out var array) || array.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<T>();
        }

        var results = new List<T>(array.GetArrayLength());
        foreach (var item in array.EnumerateArray())
        {
            results.Add(parse(item));
        }

        return results;
    }

    private async Task<JsonDocument> SendForJsonAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);

        await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return await JsonDocument.ParseAsync(contentStream, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    private Uri BuildApiUri(string relativePath)
    {
        var normalizedBase = GetNormalizedBaseUriOrThrow();
        return new Uri(normalizedBase, relativePath);
    }

    private Uri GetNormalizedBaseUriOrThrow()
    {
        var baseUrl = _settings.JiraBaseUrl?.Trim();
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("Jira base URL must be configured.");
        }

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
        {
            throw new InvalidOperationException("Jira base URL must be an absolute URL.");
        }

        return new Uri(baseUri.ToString().TrimEnd('/') + "/", UriKind.Absolute);
    }

    private bool TryGetNormalizedBaseUri(out Uri normalizedBaseUri)
    {
        normalizedBaseUri = default!;

        var baseUrl = _settings.JiraBaseUrl?.Trim();
        if (string.IsNullOrWhiteSpace(baseUrl) || !Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
        {
            return false;
        }

        normalizedBaseUri = new Uri(baseUri.ToString().TrimEnd('/') + "/", UriKind.Absolute);
        return true;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var trimmed = body.Length > 2048 ? body.Substring(0, 2048) : body;
        throw new JiraApiException(response.StatusCode, $"Jira API request failed ({(int)response.StatusCode}). {trimmed}");
    }

    private static JiraProject ParseProject(JsonElement element)
    {
        return new JiraProject
        {
            Id = GetString(element, "id"),
            Key = GetString(element, "key"),
            Name = GetString(element, "name"),
        };
    }

    private JiraIssue ParseIssue(JsonElement element)
    {
        var fields = element.TryGetProperty("fields", out var fieldsElement) ? fieldsElement : default;
        var projectElement = fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("project", out var project) ? project : default;
        var statusElement = fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("status", out var status) ? status : default;
        var assigneeElement = fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("assignee", out var assignee) ? assignee : default;
        var priorityElement = fields.ValueKind == JsonValueKind.Object && fields.TryGetProperty("priority", out var priority) ? priority : default;

        return new JiraIssue
        {
            Key = GetString(element, "key"),
            Summary = GetString(fields, "summary"),
            Description = GetDescriptionGfm(fields),
            ProjectKey = GetString(projectElement, "key"),
            Status = GetString(statusElement, "name"),
            AssigneeDisplayName = GetString(assigneeElement, "displayName"),
            Priority = GetString(priorityElement, "name"),
            PriorityIconUrl = GetString(priorityElement, "iconUrl"),
            BrowseUrl = BuildBrowseUrl(GetString(element, "key")),
        };
    }

    private string BuildBrowseUrl(string issueKey)
    {
        if (string.IsNullOrWhiteSpace(issueKey))
        {
            return string.Empty;
        }

        if (!TryGetNormalizedBaseUri(out var normalizedBase))
        {
            return string.Empty;
        }

        return new Uri(normalizedBase, $"browse/{Uri.EscapeDataString(issueKey)}").ToString();
    }

    private static string GetString(JsonElement element, string propertyName)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        if (!element.TryGetProperty(propertyName, out var value))
        {
            return string.Empty;
        }

        return value.ValueKind == JsonValueKind.String ? value.GetString() ?? string.Empty : value.ToString();
    }

    private static string GetDescriptionGfm(JsonElement fields)
    {
        if (fields.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        if (!fields.TryGetProperty("description", out var description))
        {
            return string.Empty;
        }

        if (description.ValueKind == JsonValueKind.Null || description.ValueKind == JsonValueKind.Undefined)
        {
            return string.Empty;
        }

        if (description.ValueKind == JsonValueKind.String)
        {
            return description.GetString() ?? string.Empty;
        }

        if (description.ValueKind == JsonValueKind.Object)
        {
            var rendered = RenderAdfToGfm(description);
            return string.IsNullOrWhiteSpace(rendered) ? "" : rendered;
        }

        return description.ToString();
    }

    private static string RenderAdfToGfm(JsonElement document)
    {
        if (document.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        var type = GetString(document, "type");
        if (!string.Equals(type, "doc", StringComparison.OrdinalIgnoreCase))
        {
            return string.Empty;
        }

        if (!document.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        var first = true;
        foreach (var node in content.EnumerateArray())
        {
            var block = RenderBlock(node, 0).TrimEnd();
            if (string.IsNullOrWhiteSpace(block))
            {
                continue;
            }

            if (!first)
            {
                builder.AppendLine();
                builder.AppendLine();
            }

            builder.Append(block);
            first = false;
        }

        return builder.ToString();
    }

    private static string RenderBlock(JsonElement node, int indentLevel)
    {
        if (node.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        var type = GetString(node, "type");
        return type switch
        {
            "paragraph" => RenderParagraph(node),
            "heading" => RenderHeading(node),
            "bulletList" => RenderList(node, indentLevel, ordered: false),
            "orderedList" => RenderList(node, indentLevel, ordered: true),
            "blockquote" => RenderBlockquote(node, indentLevel),
            "codeBlock" => RenderCodeBlock(node),
            "rule" => "---",
            "hardBreak" => "  \n",
            _ => RenderUnknownBlock(node, indentLevel),
        };
    }

    private static string RenderParagraph(JsonElement node)
    {
        return RenderInlineContent(node);
    }

    private static string RenderHeading(JsonElement node)
    {
        var level = 1;
        if (node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            level = GetInt(attrs, "level", 1);
        }

        level = Math.Clamp(level, 1, 6);
        var content = RenderInlineContent(node);
        if (string.IsNullOrWhiteSpace(content))
        {
            return string.Empty;
        }

        return new string('#', level) + " " + content;
    }

    private static string RenderList(JsonElement node, int indentLevel, bool ordered)
    {
        if (!node.TryGetProperty("content", out var items) || items.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        var orderStart = 1;
        if (ordered && node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            orderStart = GetInt(attrs, "order", 1);
        }

        var index = 0;
        foreach (var item in items.EnumerateArray())
        {
            var itemContent = RenderListItemContent(item, indentLevel + 1);
            if (string.IsNullOrWhiteSpace(itemContent))
            {
                continue;
            }

            var prefix = ordered ? (orderStart + index).ToString() + ". " : "- ";
            var indent = new string(' ', indentLevel * 2);
            var formatted = FormatListItem(itemContent, indent, prefix);
            if (builder.Length > 0)
            {
                builder.AppendLine();
            }

            builder.Append(formatted);
            index++;
        }

        return builder.ToString();
    }

    private static string RenderListItemContent(JsonElement node, int indentLevel)
    {
        if (!node.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var blocks = new List<string>();
        foreach (var child in content.EnumerateArray())
        {
            var block = RenderBlock(child, indentLevel).TrimEnd();
            if (!string.IsNullOrWhiteSpace(block))
            {
                blocks.Add(block);
            }
        }

        return string.Join("\n\n", blocks);
    }

    private static string RenderBlockquote(JsonElement node, int indentLevel)
    {
        if (!node.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var blocks = new List<string>();
        foreach (var child in content.EnumerateArray())
        {
            var block = RenderBlock(child, indentLevel).TrimEnd();
            if (!string.IsNullOrWhiteSpace(block))
            {
                blocks.Add(block);
            }
        }

        var text = string.Join("\n\n", blocks);
        return PrefixLines(text, "> ");
    }

    private static string RenderCodeBlock(JsonElement node)
    {
        var language = string.Empty;
        if (node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            language = GetString(attrs, "language");
        }

        var content = ExtractPlainText(node);
        return "```" + language + "\n" + content + "\n```";
    }

    private static string RenderInlineContent(JsonElement node)
    {
        if (!node.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        foreach (var child in content.EnumerateArray())
        {
            builder.Append(RenderInline(child));
        }

        return builder.ToString();
    }

    private static string RenderInline(JsonElement node)
    {
        if (node.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        var type = GetString(node, "type");
        return type switch
        {
            "text" => RenderText(node),
            "hardBreak" => "  \n",
            "emoji" => RenderEmoji(node),
            "mention" => RenderMention(node),
            "inlineCard" => RenderInlineCard(node),
            "date" => RenderDate(node),
            _ => RenderInlineContent(node),
        };
    }

    private static string RenderText(JsonElement node)
    {
        var rawText = GetString(node, "text");
        if (rawText.Length == 0)
        {
            return string.Empty;
        }

        string? link = null;
        var hasCode = false;
        var marks = new List<string>();
        if (node.TryGetProperty("marks", out var marksElement) && marksElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var mark in marksElement.EnumerateArray())
            {
                if (mark.ValueKind != JsonValueKind.Object)
                {
                    continue;
                }

                var markType = GetString(mark, "type");
                if (string.Equals(markType, "link", StringComparison.OrdinalIgnoreCase))
                {
                    if (mark.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
                    {
                        link = GetString(attrs, "href");
                    }

                    continue;
                }

                if (string.Equals(markType, "code", StringComparison.OrdinalIgnoreCase))
                {
                    hasCode = true;
                }

                marks.Add(markType);
            }
        }

        var text = hasCode ? EscapeCode(rawText) : EscapeMarkdown(rawText);
        var result = hasCode ? $"`{text}`" : text;

        foreach (var mark in marks)
        {
            result = mark switch
            {
                "strong" => $"**{result}**",
                "em" => $"*{result}*",
                "strike" => $"~~{result}~~",
                _ => result,
            };
        }

        if (!string.IsNullOrWhiteSpace(link))
        {
            result = $"[{result}]({link})";
        }

        return result;
    }

    private static string RenderEmoji(JsonElement node)
    {
        if (node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            var shortName = GetString(attrs, "shortName");
            if (!string.IsNullOrWhiteSpace(shortName))
            {
                return shortName;
            }
        }

        return string.Empty;
    }

    private static string RenderMention(JsonElement node)
    {
        if (node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            var displayName = GetString(attrs, "displayName");
            if (!string.IsNullOrWhiteSpace(displayName))
            {
                return "@" + displayName;
            }

            var id = GetString(attrs, "id");
            if (!string.IsNullOrWhiteSpace(id))
            {
                return "@" + id;
            }
        }

        return string.Empty;
    }

    private static string RenderInlineCard(JsonElement node)
    {
        if (node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            var url = GetString(attrs, "url");
            if (!string.IsNullOrWhiteSpace(url))
            {
                return url;
            }
        }

        return string.Empty;
    }

    private static string RenderDate(JsonElement node)
    {
        if (node.TryGetProperty("attrs", out var attrs) && attrs.ValueKind == JsonValueKind.Object)
        {
            var text = GetString(attrs, "text");
            if (!string.IsNullOrWhiteSpace(text))
            {
                return text;
            }

            var timestamp = GetString(attrs, "timestamp");
            if (!string.IsNullOrWhiteSpace(timestamp))
            {
                return timestamp;
            }
        }

        return string.Empty;
    }

    private static string RenderUnknownBlock(JsonElement node, int indentLevel)
    {
        var inline = RenderInlineContent(node);
        if (!string.IsNullOrWhiteSpace(inline))
        {
            return inline;
        }

        if (node.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
        {
            var blocks = new List<string>();
            foreach (var child in content.EnumerateArray())
            {
                var block = RenderBlock(child, indentLevel).TrimEnd();
                if (!string.IsNullOrWhiteSpace(block))
                {
                    blocks.Add(block);
                }
            }

            return string.Join("\n\n", blocks);
        }

        return string.Empty;
    }

    private static string FormatListItem(string content, string indent, string prefix)
    {
        var lines = content.Split('\n');
        var builder = new StringBuilder();
        var continuationIndent = indent + new string(' ', prefix.Length);
        for (var i = 0; i < lines.Length; i++)
        {
            if (i == 0)
            {
                builder.Append(indent).Append(prefix).Append(lines[i]);
            }
            else
            {
                builder.AppendLine();
                builder.Append(continuationIndent).Append(lines[i]);
            }
        }

        return builder.ToString();
    }

    private static string PrefixLines(string text, string prefix)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var lines = text.Split('\n');
        var builder = new StringBuilder();
        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0)
            {
                builder.AppendLine();
            }

            builder.Append(prefix).Append(lines[i]);
        }

        return builder.ToString();
    }

    private static string ExtractPlainText(JsonElement node)
    {
        if (!node.TryGetProperty("content", out var content) || content.ValueKind != JsonValueKind.Array)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        foreach (var child in content.EnumerateArray())
        {
            if (child.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var type = GetString(child, "type");
            if (string.Equals(type, "text", StringComparison.OrdinalIgnoreCase))
            {
                builder.Append(GetString(child, "text"));
            }
            else if (child.TryGetProperty("content", out var nested) && nested.ValueKind == JsonValueKind.Array)
            {
                builder.Append(ExtractPlainText(child));
            }
        }

        return builder.ToString();
    }

    private static string EscapeMarkdown(string text)
    {
        return text
            .Replace("\\", "\\\\")
            .Replace("*", "\\*")
            .Replace("_", "\\_")
            .Replace("`", "\\`")
            .Replace("[", "\\[")
            .Replace("]", "\\]")
            .Replace("<", "\\<")
            .Replace(">", "\\>");
    }

    private static string EscapeCode(string text)
    {
        return text.Replace("`", "``");
    }

    private static int GetInt(JsonElement element, string propertyName, int defaultValue)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return defaultValue;
        }

        if (!element.TryGetProperty(propertyName, out var value) || value.ValueKind != JsonValueKind.Number)
        {
            return defaultValue;
        }

        return value.TryGetInt32(out var result) ? result : defaultValue;
    }
}
