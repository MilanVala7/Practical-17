namespace Practical_17.DTOs.Student;

public class StudentResponseDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string RollNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Semester { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public decimal GPA { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public bool IsActive { get; set; }
}