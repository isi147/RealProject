using RealProject.Models;
using RealProject.UnitOfWork;
using RealProject.ViewModel;

namespace RealProject.Services;

public class TeacherService : IBaseService<Teacher>
{
    private readonly IUnitOfWork _unitOfWork;

    public TeacherService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void Create(Teacher entity)
    {
        _unitOfWork.TeacherRepository.Create(entity);
        _unitOfWork.SaveChange();
    }

    public void Delete(Teacher entity)
    {
        _unitOfWork.TeacherRepository.Delete(entity);
        _unitOfWork.SaveChange();
    }

    public List<Teacher> GetAll()
    {
        return _unitOfWork.TeacherRepository.GetAll();
    }

    public Teacher GetById(int id)
    {
        return _unitOfWork.TeacherRepository.GetById(id);
    }

    public void Update(Teacher entity)
    {
        _unitOfWork.TeacherRepository.Update(entity);
        _unitOfWork.SaveChange();
    }
    public List<GetAllTeacherWithGroupNameViewModel> GetAllTeacherWithGroupNameViewModels()
    {
        return _unitOfWork.TeacherRepository.GetAllTeacherWithGroupNameViewModels();
    }
}
