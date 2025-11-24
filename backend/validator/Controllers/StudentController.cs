using Microsoft.AspNetCore.Mvc;
using validator.DTOs;
using validator.Models;
using validator.Services;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpPost("create")]
    public async Task<ActionResult<Student>> CreateStudent(CreateStudentDto dto)
    {
        var student = await _studentService.CreateUserAsync(dto);
        return Ok(student);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Student?>> GetStudent(int id)
    {
        var student = await _studentService.GetUserByIdAsync(id);
        if (student == null) return NotFound();
        return Ok(student);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAllStudents()
    {
        var students = await _studentService.GetAllUsersAsync();
        return Ok(students);
    }
}
