using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SmartEmailGeneratorApi.Application.Interfaces;
using SmartEmailGeneratorApi;

namespace SmartEmailGeneratorApi.Infrastructure.Services;

public class GroqService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly GroqSettings _settings;
    private readonly ILogger<GroqService> _logger;

    public GroqService(HttpClient httpClient, IOptions<GroqSettings> settings, ILogger<GroqService> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
        _httpClient.Timeout = TimeSpan.FromSeconds(_settings.TimeoutSeconds);
    }

    public async Task<string> GenerateEmailAsync(string prompt, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Calling Groq AI with prompt length: {Length}", prompt.Length);

        var requestBody = new
        {
            model = _settings.Model,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_settings.ApiKey}");

        try
        {
            var response = await _httpClient.PostAsync(_settings.BaseUrl, content, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogDebug("Groq raw response: {Response}", responseContent);

                var result = JsonSerializer.Deserialize<GroqResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var text = result?.Choices?.FirstOrDefault()?.Message?.Content;
                if (string.IsNullOrEmpty(text))
                {
                    _logger.LogError("Groq returned empty text. Full response: {Raw}", responseContent);
                    throw new InvalidOperationException("Groq API returned empty response");
                }

                _logger.LogInformation("Groq generated {Length} chars", text.Length);
                return text;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Groq API quota exceeded (429). Response: {Error}", errorContent);
                throw new InvalidOperationException("Groq API quota exceeded");
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Groq API failed: {StatusCode}. Response: {Error}", response.StatusCode, errorContent);
                _logger.LogError("Request body sent: {RequestBody}", json);
                throw new InvalidOperationException($"Groq API failed with status {response.StatusCode}: {errorContent}");
            }
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Groq API timeout. Error: {Error}", ex.Message);
            throw new InvalidOperationException("Groq API timeout", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Groq API failed with exception. Error: {Error}", ex.Message);
            throw;
        }
    }

    private class GroqResponse
    {
        public GroqChoice[]? Choices { get; set; }
    }

    private class GroqChoice
    {
        public GroqMessage? Message { get; set; }
    }

    private class GroqMessage
    {
        public string? Content { get; set; }
    }
}
