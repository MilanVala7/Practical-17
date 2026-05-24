namespace Practical_17.DTOs.Student;

public class CreateStudentDto
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string MobileNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string RollNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Semester { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    [Range(0.0, 10.0)]
    public decimal GPA { get; set; }
}
