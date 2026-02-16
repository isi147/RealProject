using RealProject.DTOs;
using RealProject.Models;
using RealProject.UnitOfWork;

namespace RealProject.Services;

public class StudentService : IBaseService<Student>
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void Create(Student entity)
    {
        _unitOfWork.StudentRepository.Create(entity);
        _unitOfWork.SaveChange();
    }

    public void Delete(Student entity)
    {
        _unitOfWork.StudentRepository.Delete(entity);
        _unitOfWork.SaveChange();
    }

    public List<Student> GetAll()
    {
        return _unitOfWork.StudentRepository.GetAll();
    }

    public Student GetById(int id)
    {
        return _unitOfWork.StudentRepository.GetById(id);
    }

    public void Update(Student entity)
    {
        _unitOfWork.StudentRepository.Update(entity);
        _unitOfWork.SaveChange();
    }
    public List<StudentInfoDto> StudentInfoDtos()
    {
        //var students = _unitOfWork.StudentRepository.GetAll();
        //var groups = _unitOfWork.GroupRepository.GetAll();
        //var studentInfoDtos = from student in students
        //                      join group in groups on student.GroupId equals group.Id
        //                      select new StudentInfoDto
        //                      {
        //                          Id = student.Id,
        //                          Name = student.Name,
        //                          Surname = student.Surname,
        //                          GroupName = group.Name
        //                      };
        //return studentInfoDtos.ToList();
        var students = _unitOfWork.StudentRepository.GetAllStudentWithGroupName();
        return students;
    }
    public List<Student> GetStudentsByTeacherId(int teacherId)
    {
        return _unitOfWork.StudentRepository.GetStudentsByTeacherId(teacherId);
    }
}
