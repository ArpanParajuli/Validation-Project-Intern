using validator.DTOs;
using validator.Models;


namespace validator.Services
{
public interface IStudentService
{
    Task<Student> CreateUserAsync(CreateStudentDto dto);
    Task<Student?> GetUserByIdAsync(int id);
    Task<IEnumerable<Student>> GetAllUsersAsync();
    Task<Student> UpdateUserAsync(Student user);
    Task DeleteUserAsync(int id);
}
}

