using RealProject.Models;
using RealProject.Repositories;

namespace RealProject.UnitOfWork;

public interface IUnitOfWork
{
    IGroupRepository GroupRepository { get; }
    IStudentRepository StudentRepository { get; }
    //ITeacherRepository TeacherRepository { get; }
    int SaveChange();
}
