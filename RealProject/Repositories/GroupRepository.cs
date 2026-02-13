using RealProject.Context;
using RealProject.Models;

namespace RealProject.Repositories;

public class GroupRepository : GenericRepository<Group>, IGroupRepository
{
    public GroupRepository(BombaDbContext context) : base(context)
    {
    }

}
