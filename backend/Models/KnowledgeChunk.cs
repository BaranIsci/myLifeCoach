namespace NippardCoach.Api.Models;

public class KnowledgeChunk
{
    public int Id { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
}
