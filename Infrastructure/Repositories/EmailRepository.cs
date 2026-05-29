using Microsoft.EntityFrameworkCore;
using SmartEmailGeneratorApi.Application.DTOs;
using SmartEmailGeneratorApi.Application.Interfaces;
using SmartEmailGeneratorApi.Domain.Entities;
using SmartEmailGeneratorApi.Infrastructure.Data;

namespace SmartEmailGeneratorApi.Infrastructure.Repositories;

public class EmailRepository : IEmailRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EmailRepository> _logger;

    public EmailRepository(ApplicationDbContext context, ILogger<EmailRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<EmailHistory?> GetByTopicToneLanguageAsync(string topic, string tone, string language, CancellationToken cancellationToken = default)
    {
        return await _context.EmailHistories
            .Where(e => e.Topic == topic && e.Tone == tone && e.Language == language)
            .OrderByDescending(e => e.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(EmailHistory emailHistory, CancellationToken cancellationToken = default)
    {
        await _context.EmailHistories.AddAsync(emailHistory, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Email history saved with ID: {Id}", emailHistory.Id);
    }

    public async Task<EmailHistoryListResponse> GetPagedAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = _context.EmailHistories.OrderByDescending(e => e.CreatedAt);
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EmailHistoryItem
            {
                Id = e.Id,
                Topic = e.Topic,
                Tone = e.Tone,
                Language = e.Language,
                Subject = e.Subject,
                CreatedAt = e.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new EmailHistoryListResponse
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<EmailHistory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.EmailHistories.FindAsync(new object[] { id }, cancellationToken);
    }
}
