using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RealProject.Context;
using RealProject.DTOs;
using RealProject.Models;
using System.Data;

namespace RealProject.Repositories;

public class StudentRepository: GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(BombaDbContext context) : base(context)
    {
    }

    public List<StudentInfoDto> GetAllStudentWithGroupName()
    {
        //EfCore
        //List<StudentInfoDto> studentInfoDtos = new List<StudentInfoDto>();
        //var students = _context.Students.ToList();
        //var groups = _context.Groups.ToList();
        //foreach (var student in students)
        //{
        //    var studentInfoDto = new StudentInfoDto
        //    {
        //        Id = student.Id,
        //        Name = student.Name,
        //        Surname = student.Surname,
        //        GroupName = groups.FirstOrDefault(g => g.Id == student.GroupId)?.Name
        //    };
        //    studentInfoDtos.Add(studentInfoDto);
        //}
        //return studentInfoDtos;

        //Dapper
        var connectionString = _context.Database.GetConnectionString();
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var studentInfoDtos = connection.Query<StudentInfoDto>("SELECT s.Id, s.Name, s.Surname, g.Name AS GroupName FROM Students s JOIN Groups g ON s.GroupId = g.Id").ToList();
            return studentInfoDtos;
        }
    }

    public List<Student> GetStudentsByTeacherId(int teacherId)
    {
        //EfCore
        //var param = new SqlParameter("@TeacherId", teacherId);

        //var students = _context.Students
        //    .FromSqlRaw("EXEC GetStudentsByTeacherId @TeacherId", param)
        //    .ToList();

        //return students;

        //Dapper
        var connectionString = _context.Database.GetConnectionString();
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var students = connection.Query<Student>("GetStudentsByTeacherId", new { TeacherId = teacherId }, commandType: CommandType.StoredProcedure).ToList();
            return students;

        }
    }
}
