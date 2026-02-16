using RealProject.Models;
using RealProject.ViewModel;

namespace RealProject.Repositories;

public interface ITeacherRepository:IGenericRepository<Teacher>
{
    public List<GetAllTeacherWithGroupNameViewModel> GetAllTeacherWithGroupNameViewModels();
}
