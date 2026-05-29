namespace SmartEmailGeneratorApi.Application.Interfaces;

public interface IEmailCleaner
{
    Task<(string Subject, string Body)> CleanEmailAsync(string rawResponse);
}
