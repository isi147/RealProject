using Microsoft.EntityFrameworkCore;
using RealProject.Context;
using RealProject.DTOs;
using RealProject.Models;

namespace RealProject.Repositories;

public class StudentRepository: GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(BombaDbContext context) : base(context)
    {
    }

    public List<StudentInfoDto> GetAllStudentWithGroupName()
    {
        List<StudentInfoDto> studentInfoDtos = new List<StudentInfoDto>();
        var students = _context.Students.ToList();
        var groups = _context.Groups.ToList();
        foreach (var student in students)
        {
            var studentInfoDto = new StudentInfoDto
            {
                Id = student.Id,
                Name = student.Name,
                Surname = student.Surname,
                GroupName = groups.FirstOrDefault(g => g.Id == student.GroupId)?.Name
            };
            studentInfoDtos.Add(studentInfoDto);
        }
        return studentInfoDtos;
    }
}
