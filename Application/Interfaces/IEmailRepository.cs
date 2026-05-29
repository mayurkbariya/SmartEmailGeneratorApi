using SmartEmailGeneratorApi.Application.DTOs;
using SmartEmailGeneratorApi.Domain.Entities;

namespace SmartEmailGeneratorApi.Application.Interfaces;

public interface IEmailRepository
{
    Task<EmailHistory?> GetByTopicToneLanguageAsync(string topic, string tone, string language, CancellationToken cancellationToken = default);
    Task AddAsync(EmailHistory emailHistory, CancellationToken cancellationToken = default);
    Task<EmailHistoryListResponse> GetPagedAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<EmailHistory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
