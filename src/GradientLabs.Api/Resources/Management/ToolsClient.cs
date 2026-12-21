using GradientLabs.Api.Http;

namespace GradientLabs.Api;

public sealed class ToolsClient
{
    private readonly HttpPipeline _pipeline;

    internal ToolsClient(HttpPipeline pipeline)
    {
        _pipeline = pipeline;
    }

    /// <summary>Lists the company's webhook, HTTP, async and draft tools, followed by the MCP tools it has switched on. Interactive tools are omitted.</summary>
    public async Task<IReadOnlyList<Tool>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await _pipeline.SendAsync<ListToolsResponse>(HttpMethod.Get, "/tools", null, cancellationToken).ConfigureAwait(false);
        return response.Tools;
    }

    public Task<Tool> CreateAsync(CreateToolRequest request, CancellationToken cancellationToken = default)
        => _pipeline.SendAsync<Tool>(HttpMethod.Post, "/tools", request, cancellationToken);

    /// <summary>Reads a tool by ID, including an MCP tool that <see cref="ListAsync"/> returns. Reading an interactive tool returns a 404.</summary>
    public Task<Tool> ReadAsync(string toolId, CancellationToken cancellationToken = default)
        => ReadAsync(toolId, null, cancellationToken);

    /// <summary>Reads a tool by ID, including an MCP tool that <see cref="ListAsync"/> returns. Reading an interactive tool returns a 404.</summary>
    /// <param name="toolId">The ID of the tool.</param>
    /// <param name="version">The version of the tool to read. Leave it null to read the tool's current version.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    public Task<Tool> ReadAsync(string toolId, long? version, CancellationToken cancellationToken = default)
    {
        var qs = QueryBuilder.Build(new Dictionary<string, string?> { ["version"] = version?.ToString(System.Globalization.CultureInfo.InvariantCulture) });
        return _pipeline.SendAsync<Tool>(HttpMethod.Get, $"/tools/{Uri.EscapeDataString(toolId)}{qs}", null, cancellationToken);
    }

    /// <summary>
    /// Creates a new revision of a tool. Its name and type cannot change, except that a draft tool becomes a webhook, HTTP or
    /// async tool when you send that configuration. A tool kept in your repository, which includes every tool made with
    /// <see cref="CreateAsync"/>, cannot be updated here: edit its file on a branch instead.
    /// </summary>
    public Task<Tool> UpdateAsync(string toolId, UpdateToolRequest request, CancellationToken cancellationToken = default)
        => _pipeline.SendAsync<Tool>(HttpMethod.Put, $"/tools/{Uri.EscapeDataString(toolId)}", request, cancellationToken);

    public Task DeleteAsync(string toolId, CancellationToken cancellationToken = default)
        => _pipeline.SendAsync(HttpMethod.Delete, $"/tools/{Uri.EscapeDataString(toolId)}", null, cancellationToken);

    public Task<ExecuteToolResponse> ExecuteAsync(string toolId, ExecuteToolRequest request, CancellationToken cancellationToken = default)
        => _pipeline.SendAsync<ExecuteToolResponse>(HttpMethod.Post, $"/tools/{Uri.EscapeDataString(toolId)}/execute", request, cancellationToken);
}
