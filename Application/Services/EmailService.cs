using SmartEmailGeneratorApi.Application.DTOs;
using SmartEmailGeneratorApi.Application.Interfaces;
using SmartEmailGeneratorApi.Domain.Entities;

namespace SmartEmailGeneratorApi.Application.Services;

public class EmailService : IEmailService
{
    private readonly IAIService _aiService;
    private readonly IEmailCleaner _emailCleaner;
    private readonly IEmailRepository _repository;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IAIService aiService, IEmailCleaner emailCleaner, IEmailRepository repository, ILogger<EmailService> logger)
    {
        _aiService = aiService;
        _emailCleaner = emailCleaner;
        _repository = repository;
        _logger = logger;
    }

    public async Task<GenerateEmailResponse> GenerateEmailAsync(GenerateEmailRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating email for topic: {Topic}, tone: {Tone}, language: {Language}", 
            request.Topic, request.Tone, request.Language);

        // Check if we already have a cached result for this combination
        var existingEmail = await _repository.GetByTopicToneLanguageAsync(
            request.Topic, request.Tone, request.Language, cancellationToken);

        /*if (existingEmail != null)
        {
            _logger.LogInformation("Cache hit! Returning cached email with ID: {Id}", existingEmail.Id);
            
            // Clean cached response for consistency (legacy data)
            var (cleanSubject, cleanBody) = await _emailCleaner.CleanEmailAsync(existingEmail.Response);
            return new GenerateEmailResponse
            {
                Subject = cleanSubject,
                Body = cleanBody,
                HistoryId = existingEmail.Id,
                CreatedAt = existingEmail.CreatedAt,
                IsCached = true
            };
        }*/
        if (existingEmail != null)
        {
            _logger.LogInformation("Cache hit! Returning cached email with ID: {Id}", existingEmail.Id);

            var (cleanSubject, cleanBody) = await _emailCleaner.CleanEmailAsync(existingEmail.Response);

            // ✅ FIX: use stored subject OR fallback to topic
            var subject = !string.IsNullOrWhiteSpace(existingEmail.Subject)
                ? existingEmail.Subject
                : existingEmail.Topic;

            return new GenerateEmailResponse
            {
                Subject = subject,
                Body = cleanBody,
                HistoryId = existingEmail.Id,
                CreatedAt = existingEmail.CreatedAt,
                IsCached = true
            };
        }

        // No cache found, generate new email
        _logger.LogInformation("Cache miss. Generating new email via AI...");
        
        var prompt = PromptBuilder.BuildEmailPrompt(request.Topic, request.Tone, request.Language);
        
        // Generate email using Groq AI Service
        _logger.LogInformation("Using Groq AI Service");
        var aiResponse = await _aiService.GenerateEmailAsync(prompt, cancellationToken);
        _logger.LogInformation("Groq AI Service succeeded");

        // Clean the AI response
        var (newSubject, newBody) = await _emailCleaner.CleanEmailAsync(aiResponse);
        _logger.LogDebug("Cleaned email: subject='{Subject}', body length={Length}", newSubject, newBody.Length);
        
        var emailHistory = new EmailHistory(request.Topic, request.Tone, request.Language, prompt, newBody)
        {
            Subject = newSubject
        };
        await _repository.AddAsync(emailHistory, cancellationToken);

        _logger.LogInformation("Clean email generated and saved with ID: {Id}", emailHistory.Id);

        return new GenerateEmailResponse
        {
            Subject = newSubject,
            Body = newBody,
            HistoryId = emailHistory.Id,
            CreatedAt = emailHistory.CreatedAt,
            IsCached = false
        };
    }

    public async Task<EmailHistoryListResponse> GetEmailHistoryAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Fetching email history page {Page} size {PageSize}", page, pageSize);
        
        return await _repository.GetPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<GenerateEmailResponse?> GetEmailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var history = await _repository.GetByIdAsync(id, cancellationToken);
        if (history == null) return null;

        var (_, cleanBody) = await _emailCleaner.CleanEmailAsync(history.Response);

        return new GenerateEmailResponse
        {
            Subject = history.Subject,
            Body = cleanBody,
            HistoryId = history.Id,
            CreatedAt = history.CreatedAt,
            IsCached = true
        };
    }
}
