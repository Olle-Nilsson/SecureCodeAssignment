using System.ComponentModel.DataAnnotations;

namespace todo.api.ViewModels;

public class TodoItemPostViewModel
{
    [Required]
    [MaxLength(128, ErrorMessage = "Value must be 128 characters or less")]
    public required string Value { get; set; }
}
