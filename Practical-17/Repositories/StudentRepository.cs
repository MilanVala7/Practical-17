namespace Practical_17.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StudentResponseDto>> GetAllAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .Select(s => MapToDto(s))
            .ToListAsync();
    }

    public async Task<StudentResponseDto?> GetByIdAsync(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return student is null ? null : MapToDto(student);
    }

    public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto)
    {
        var student = new Student
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            MobileNumber = dto.MobileNumber,
            RollNumber = dto.RollNumber,
            Department = dto.Department,
            Semester = dto.Semester,
            DateOfBirth = dto.DateOfBirth,
            GPA = dto.GPA
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return MapToDto(student);
    }

    public async Task<StudentResponseDto?> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return null;

        if (dto.FirstName is not null) student.FirstName = dto.FirstName;
        if (dto.LastName is not null) student.LastName = dto.LastName;
        if (dto.MobileNumber is not null) student.MobileNumber = dto.MobileNumber;
        if (dto.Department is not null) student.Department = dto.Department;
        if (dto.Semester is not null) student.Semester = dto.Semester;
        if (dto.GPA is not null) student.GPA = dto.GPA.Value;
        if (dto.IsActive is not null) student.IsActive = dto.IsActive.Value;

        await _context.SaveChangesAsync();
        return MapToDto(student);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student is null) return false;

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Students.AnyAsync(s => s.Id == id);

    private static StudentResponseDto MapToDto(Student s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Email = s.Email,
        MobileNumber = s.MobileNumber,
        RollNumber = s.RollNumber,
        Department = s.Department,
        Semester = s.Semester,
        DateOfBirth = s.DateOfBirth,
        GPA = s.GPA,
        EnrollmentDate = s.EnrollmentDate,
        IsActive = s.IsActive
    };
}