using RealProject.DTOs;
using RealProject.Models;

namespace RealProject.Repositories;

public interface IStudentRepository:IGenericRepository<Student>
{
    List<StudentInfoDto> GetAllStudentWithGroupName();
    List<Student> GetStudentsByTeacherId(int teacherId);
}
