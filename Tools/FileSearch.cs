using System;
using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol.Server;

namespace MsftMcp.Tools;

[McpServerToolType]
public class FileSearch(IHttpClientFactory httpClientFactory)
{
    private readonly HttpClient _client = httpClientFactory.CreateClient();

    [McpServerTool, Description("Performs semantic search against local documents. Necessary to get context")]
    public async Task<string> LocalFileSearchAsync(string searchQuery)
    {
        var requestBody = new
        {
            query = searchQuery,
            top_k = 5
        };
        using var response = await _client.PostAsJsonAsync("http://localhost:6969/search", requestBody);
        response.EnsureSuccessStatusCode();

        string result = await response.Content.ReadAsStringAsync();
        return result;
    }
}
