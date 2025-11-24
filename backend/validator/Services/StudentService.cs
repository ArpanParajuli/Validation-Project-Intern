using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using validator.DTOs;
using validator.Models;
using validator.UnitOfWork;


namespace validator.Services
{
public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;


    public StudentService(IUnitOfWork unitOfWork , IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Student> CreateUserAsync([FromBody]CreateStudentDto dto)
    {
        
        var student = _mapper.Map<Student>(dto);

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.SaveAsync();

        return student;
    }

    public async Task<Student?> GetUserByIdAsync(int id)
    {
        return await _unitOfWork.Students.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Student>> GetAllUsersAsync()
    {
        return await _unitOfWork.Students.GetAllAsync();
    }

    public async Task<Student> UpdateUserAsync(Student user)
    {
        _unitOfWork.Students.Update(user);
        await _unitOfWork.SaveAsync();
        return user;
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _unitOfWork.Students.GetByIdAsync(id);
        if (user == null)
            throw new Exception("User not found!");

        _unitOfWork.Students.Delete(user);
        await _unitOfWork.SaveAsync();
    }
}


}