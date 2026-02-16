using RealProject.Context;
using RealProject.Repositories;

namespace RealProject.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly BombaDbContext _context;

    public UnitOfWork(BombaDbContext context)
    {
        _context = context;
    }

    public IGroupRepository GroupRepository => new GroupRepository(_context);
    public IStudentRepository StudentRepository => new StudentRepository(_context);
    public ITeacherRepository TeacherRepository => new TeacherRepository(_context);

    public int SaveChange()
    {
        return _context.SaveChanges();
    }
}
