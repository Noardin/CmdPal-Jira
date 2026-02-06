using System.Text.Json;

namespace Jira.Services.Mappers;

internal interface IAdfDescriptionRenderer
{
    string Render(JsonElement document);
}
