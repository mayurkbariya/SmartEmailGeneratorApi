namespace SmartEmailGeneratorApi.Application.Interfaces;

public interface IAIService
{
    Task<string> GenerateEmailAsync(string prompt, CancellationToken cancellationToken = default);
}
