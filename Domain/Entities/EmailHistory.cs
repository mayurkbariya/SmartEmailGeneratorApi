using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartEmailGeneratorApi.Domain.Entities;

public class EmailHistory
{
    [Key]
    public Guid Id { get; private set; }
    
    [Required]
    [MaxLength(500)]
    public string Topic { get; private set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Tone { get; private set; } = string.Empty;
    
    [Required]
    [MaxLength(10)]
    public string Language { get; private set; } = string.Empty;
    
    [Required]
    public string Prompt { get; private set; } = string.Empty;
    
    [Required]
    public string Response { get; private set; } = string.Empty;
    
    [MaxLength(500)]
    public string Subject { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; private set; }
    
    public EmailHistory(string topic, string tone, string language, string prompt, string response)
    {
        Id = Guid.NewGuid();
        Topic = topic;
        Tone = tone;
        Language = language;
        Prompt = prompt;
        Response = response;
        CreatedAt = DateTime.UtcNow;
        //Subject = ExtractSubjectFromResponse(response);
        Subject = ExtractSubjectFromResponse(response, topic);
    }

    private EmailHistory() { }

    /*private static string ExtractSubjectFromResponse(string response)
    {
        if (string.IsNullOrWhiteSpace(response))
            return "No Subject";
        
        var lines = response.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith("Subject:", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Subject :", StringComparison.OrdinalIgnoreCase))
            {
                var subject = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                if (!string.IsNullOrWhiteSpace(subject))
                    return subject.Length > 500 ? subject.Substring(0, 500) : subject;
            }
        }
        
        return "Email Generated";
    }*/

    private static string ExtractSubjectFromResponse(string response, string topic = "")
    {
        if (string.IsNullOrWhiteSpace(response))
            return GenerateFallbackSubject(topic);

        var lines = response.Split('\n');

        foreach (var line in lines)
        {
            var trimmed = line.Trim();

            if (trimmed.StartsWith("Subject:", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Subject :", StringComparison.OrdinalIgnoreCase))
            {
                var subject = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();

                if (!string.IsNullOrWhiteSpace(subject))
                    return subject.Length > 200 ? subject.Substring(0, 200) : subject;
            }
        }

        // ❗ IMPORTANT: fallback if subject not found
        return GenerateFallbackSubject(topic);
    }

    private static string GenerateFallbackSubject(string topic)
    {
        if (string.IsNullOrWhiteSpace(topic))
            return "Generated Email";

        // simple clean subject
        return topic.Length > 100 ? topic.Substring(0, 100) : topic;
    }
}
