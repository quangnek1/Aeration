using Contracts.Abstractions.Entities.Domains;
using Infrastructure.Common;

namespace AerationSterilize.Persistence.Repositories;
public class RepositoryBase<T, K> : RepositoryBaseCommon<T, K, ApplicationDbContext> where T : EntityBase<K>
{
    public RepositoryBase(ApplicationDbContext context) : base(context)
    {
    }
}
