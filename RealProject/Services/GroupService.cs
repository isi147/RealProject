using RealProject.Models;
using RealProject.UnitOfWork;

namespace RealProject.Services;

public class GroupService : IBaseService<Group>
{
    protected IUnitOfWork _unitOfWork;

    public GroupService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void Create(Group entity)
    {
        _unitOfWork.GroupRepository.Create(entity);
        _unitOfWork.SaveChange();
    }

    public void Delete(Group entity)
    {
        _unitOfWork.GroupRepository.Delete(entity);
        _unitOfWork.SaveChange();
    }

    public List<Group> GetAll()
    {
        return _unitOfWork.GroupRepository.GetAll();
    }

    public Group GetById(int id)
    {
        return _unitOfWork.GroupRepository.GetById(id);
    }

    public void Update(Group entity)
    {
        _unitOfWork.GroupRepository.Update(entity);
        _unitOfWork.SaveChange();
    }
}
