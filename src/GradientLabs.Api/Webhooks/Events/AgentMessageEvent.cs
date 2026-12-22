namespace GradientLabs.Api;

public sealed class AgentMessageEvent : WebhookEvent
{
    public string Body { get; init; } = string.Empty;
    public int Total { get; init; }
    public int Sequence { get; init; }
    public string? Intent { get; init; }
    public bool IsHolding { get; init; }
    public WebhookConversation Conversation { get; init; } = new();

    /// <summary>Your identifier for the last customer message received before the agent wrote this batch of replies. Null if unknown.</summary>
    public string? LastCustomerMessageId { get; init; }

    /// <summary>Images the agent sends with the message. Empty when the message has none.</summary>
    public IReadOnlyList<AgentMessageAttachment> Attachments { get; init; } = [];
}

/// <summary>An image the agent sends with a message.</summary>
public sealed class AgentMessageAttachment
{
    /// <summary>The kind of attachment. Always <see cref="AttachmentType.Image"/>.</summary>
    public AttachmentType Type { get; init; }

    /// <summary>A fully qualified URL to download the image from.</summary>
    public string Url { get; init; } = string.Empty;
}
