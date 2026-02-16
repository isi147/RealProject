using Microsoft.EntityFrameworkCore;
using RealProject.Context;
using RealProject.Models;
using RealProject.ViewModel;

namespace RealProject.Repositories;

public class TeacherRepository: GenericRepository<Teacher>, ITeacherRepository
{
    public TeacherRepository(BombaDbContext context) : base(context)
    {
    }

    public List<GetAllTeacherWithGroupNameViewModel> GetAllTeacherWithGroupNameViewModels()
    {
        var data = _context.GetAllTeacherWithGroupNames
    .FromSqlRaw("SELECT * FROM GetAllTeacherWithGroupNameView")
    .ToList();
        return data;
    }
}
