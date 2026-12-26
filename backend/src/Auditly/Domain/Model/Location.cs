using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Model;

public class Location
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string City { get; set; }

    [Required]
    [MaxLength(20)]
    public string ZipCode { get; set; }

    [Required]
    [MaxLength(100)]
    public string Address { get; set; }

    // Audit mezők
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }

    // Visszamutató navigációs kapcsolat
    public ICollection<Entrepreneur> Entrepreneurs { get; set; } = new List<Entrepreneur>();
}