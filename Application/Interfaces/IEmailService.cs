using SmartEmailGeneratorApi.Application.DTOs;

namespace SmartEmailGeneratorApi.Application.Interfaces;

public interface IEmailService
{
    Task<GenerateEmailResponse> GenerateEmailAsync(GenerateEmailRequest request, CancellationToken cancellationToken = default);
    Task<EmailHistoryListResponse> GetEmailHistoryAsync(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<GenerateEmailResponse?> GetEmailByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
