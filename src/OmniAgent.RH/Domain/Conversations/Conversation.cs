namespace OmniAgent.HR.Domain.Conversations;

public sealed class Conversation
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Domain { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime LastActivityAt { get; private set; }
    public Conversation(Guid userId, string domain)
    {
        Id = Guid.NewGuid();

        UserId = userId;

        Domain = domain;

        StartedAt = DateTime.UtcNow;

        LastActivityAt = DateTime.UtcNow;
    }
    public void Touch()
    {
        LastActivityAt = DateTime.UtcNow;
    }
}