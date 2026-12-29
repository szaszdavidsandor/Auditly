using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Model;

public class Entrepreneur
{
    public int Id { get; set; }

    // User idegen kulcs (unique)
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string CompanyName { get; set; }

    [Required]
    [MaxLength(13)]
    public string TaxNumber { get; set; }

    public int? LocationId { get; set; }
    public Location? Location { get; set; }

    public int? TaxationFormatId { get; set; }
    public TaxationFormat? TaxationFormat { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
}