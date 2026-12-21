using GradientLabs.Api.Http;

namespace GradientLabs.Api;

public sealed class HandOffTargetsClient
{
    private readonly HttpPipeline _pipeline;

    internal HandOffTargetsClient(HttpPipeline pipeline)
    {
        _pipeline = pipeline;
    }

    public async Task<IReadOnlyList<HandOffTarget>> ListAsync(CancellationToken cancellationToken = default)
    {
        var response = await _pipeline.SendAsync<ListHandOffTargetsResponse>(HttpMethod.Get, "/hand-off-targets", null, cancellationToken).ConfigureAwait(false);
        return response.Targets;
    }

    public Task UpsertAsync(UpsertHandOffTargetRequest request, CancellationToken cancellationToken = default)
        => _pipeline.SendAsync(HttpMethod.Post, "/hand-off-targets", request, cancellationToken);

    /// <summary>Deletes a hand-off target by the ID it was created with. Deleting an already deleted target succeeds.</summary>
    public Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var qs = QueryBuilder.Build(new Dictionary<string, string?> { ["id"] = id });
        return _pipeline.SendAsync(HttpMethod.Delete, $"/hand-off-targets{qs}", null, cancellationToken);
    }
}
