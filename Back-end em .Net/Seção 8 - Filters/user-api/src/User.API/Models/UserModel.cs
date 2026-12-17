
using System.ComponentModel.DataAnnotations;

namespace User.API.Models;

public class UserModel
{
    public int Id { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? ConfirmPassword { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? MaritalStatus { get; set; }
    public string? Phone { get; set; }
    public string? AlternatePhone { get; set; }
    public string? Passport { get; set; }
    public string? Document { get; set; }
}