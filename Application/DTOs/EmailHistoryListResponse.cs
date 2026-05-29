namespace SmartEmailGeneratorApi.Application.DTOs;

public class EmailHistoryListResponse
{
    public List<EmailHistoryItem> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class EmailHistoryItem
{
    public Guid Id { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string Tone { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
