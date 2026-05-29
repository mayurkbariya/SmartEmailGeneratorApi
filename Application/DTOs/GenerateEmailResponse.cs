namespace SmartEmailGeneratorApi.Application.DTOs;

public class GenerateEmailResponse
{
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public Guid HistoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsCached { get; set; }
}
