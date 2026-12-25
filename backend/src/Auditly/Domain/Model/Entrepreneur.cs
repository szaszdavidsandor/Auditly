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

    [Required]
    public string Iban { get; set; }

    [Required]
    [MaxLength(30)]
    public string Phone { get; set; }

    public int? LocationId { get; set; }
    public Location? Location { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }
}