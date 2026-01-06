using System.ComponentModel.DataAnnotations;

namespace UomApi.Services.Models;

public class UpdateUnitOfMeasurementRequest
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    [RegularExpression(@"^[A-Z0-9_]+$", ErrorMessage = "Code must contain only uppercase letters, numbers, and underscores")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public bool IsActive { get; set; }
}

