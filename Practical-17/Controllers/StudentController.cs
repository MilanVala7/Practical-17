namespace Practical_17.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentController : ControllerBase
{
    private readonly IStudentRepository _studentRepo;

    public StudentController(IStudentRepository studentRepo)
    {
        _studentRepo = studentRepo;
    }

    /// <summary>Get all students</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _studentRepo.GetAllAsync();
        return Ok(students);
    }

    /// <summary>Get student by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _studentRepo.GetByIdAsync(id);
        if (student is null)
            return NotFound(new { message = $"Student with ID {id} not found." });

        return Ok(student);
    }

    /// <summary>Create a new student (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var student = await _studentRepo.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    /// <summary>Update a student (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var student = await _studentRepo.UpdateAsync(id, dto);
        if (student is null)
            return NotFound(new { message = $"Student with ID {id} not found." });

        return Ok(student);
    }

    /// <summary>Delete a student (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentRepo.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Student with ID {id} not found." });

        return NoContent();
    }
}