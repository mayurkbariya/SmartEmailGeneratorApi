using System.ComponentModel.DataAnnotations;

namespace SmartEmailGeneratorApi.Application.DTOs;

public class GenerateEmailRequest
{
    [Required]
    [MinLength(5)]
    [MaxLength(500)]
    public string Topic { get; set; } = string.Empty;
    
    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public string Tone { get; set; } = string.Empty;
    
    [Required]
    [MinLength(2)]
    [MaxLength(10)]
    [RegularExpression("^[a-zA-Z]{2,10}$")]
    public string Language { get; set; } = string.Empty;
}
