using System;
using System.ComponentModel.DataAnnotations;

namespace todo.api.ViewModels;

public class UserRegisterPostViewModel
{
    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    public required string Password { get; set; }
}
