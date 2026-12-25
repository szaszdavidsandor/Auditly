using Domain.Enum;
using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.Model;

public class User
{
    
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; }

    [Required]
    [MaxLength(30)]
    public string Phone { get; set; }

    [Required]
    public byte[] PasswordHash { get; set; }

    [Required]
    public byte[] PasswordSalt { get; set; }


    [Required]
    public Role Role { get; set; }  // 'Entrepreneur', 'Accountant', 'Admin'


    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }



    // navigációs tulajdonságok 
    public Entrepreneur? Entrepreneur { get; set; }
    public Accountant? Accountant { get; set; }
}