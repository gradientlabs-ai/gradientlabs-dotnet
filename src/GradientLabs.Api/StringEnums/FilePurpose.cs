namespace GradientLabs.Api;

/// <summary>What a workspace file is for.</summary>
public readonly record struct FilePurpose(string Value)
{
    /// <summary>A file that can be attached to a back-office test case.</summary>
    public static readonly FilePurpose TestCase = new("test_case");

    /// <summary>An image the AI agent can send, with a title and a description.</summary>
    public static readonly FilePurpose AgentMedia = new("agent_media");

    public override string ToString() => Value;
    public static implicit operator string(FilePurpose v) => v.Value;
}
