namespace SmartEmailGeneratorApi.Application.Services;

public static class PromptBuilder
{
    public static string BuildEmailPrompt(string topic, string tone, string language)
    {
        return $@"You are an expert email copywriter. Write a professional {tone} email about ""{topic}"" in {language}.

        Requirements:
        1. Include a clear, concise subject line at the beginning (format: Subject: [your subject])
        2. Write in {tone} tone
        3. Language: {language}
        4. Structure the email properly with greeting, body, and closing
        5. Keep it professional and appropriate for the context
        6. Ensure the content is relevant to the topic
        
        Please generate a complete email with subject and body.";
    }
}
