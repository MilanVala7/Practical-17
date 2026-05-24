namespace Practical_17.DTOs.Student;

public class UpdateStudentDto
{
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    [Phone]
    public string? MobileNumber { get; set; }

    [MaxLength(100)]
    public string? Department { get; set; }

    [MaxLength(20)]
    public string? Semester { get; set; }

    [Range(0.0, 10.0)]
    public decimal? GPA { get; set; }

    public bool? IsActive { get; set; }
}
