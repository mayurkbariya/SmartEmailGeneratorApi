using SmartEmailGeneratorApi.Application.Interfaces;

namespace SmartEmailGeneratorApi.Application.Services;

public class EmailCleaner : IEmailCleaner
{
    public async Task<(string Subject, string Body)> CleanEmailAsync(string rawResponse)
    {
        await Task.CompletedTask;
        
        if (string.IsNullOrWhiteSpace(rawResponse))
            return ("No Subject", "No content");
        
        string subject = "No Subject";
        string body = rawResponse;
        
        var lines = rawResponse.Split('\n');
        var subjectFound = false;
        var bodyLines = new List<string>();
        
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (!subjectFound && (trimmed.StartsWith("Subject:", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("Subject :", StringComparison.OrdinalIgnoreCase)))
            {
                subject = trimmed.Substring(trimmed.IndexOf(':') + 1).Trim();
                subjectFound = true;
            }
            else if (!string.IsNullOrWhiteSpace(trimmed))
            {
                bodyLines.Add(line);
            }
        }
        
        body = string.Join("\n", bodyLines).Trim();
        
        if (string.IsNullOrWhiteSpace(body))
            body = rawResponse;
        
        return (subject, body);
    }
}
