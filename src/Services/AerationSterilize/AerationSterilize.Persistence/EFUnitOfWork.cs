namespace AerationSterilize.Persistence;
public class EFUnitOfWork : UnitOfWork<ApplicationDbContext>
{
    public EFUnitOfWork(ApplicationDbContext context) : base(context)
    {
    }
}
