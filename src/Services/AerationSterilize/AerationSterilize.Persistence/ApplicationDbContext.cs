using AerationSterilize.Domain.Entities;
using AerationSterilize.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Action = AerationSterilize.Domain.Entities.Identity.Action;

namespace AerationSterilize.Persistence;
public class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    => builder.ApplyConfigurationsFromAssembly(AssemblyReference.Assembly);

    public DbSet<AppUser> AppUses { get; set; }
    public DbSet<Action> Actions { get; set; }
    public DbSet<Function> Functions { get; set; }
    public DbSet<ActionInFunction> ActionInFunctions { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserSession> UserSessions { get; set; }

    public DbSet<AerationColumn> AerationColumns { get; set; }
    public DbSet<AerationPosition> AerationPositions { get; set; }
    public DbSet<Batch> Batches { get; set; }
    public DbSet<BatchItem> BatchItems { get; set; }
    public DbSet<DataAmiQ411> DataAmiQ411s { get; set; }
    public DbSet<BatchInAerationPosition> BatchInAerationPositions { get; set; }
    public DbSet<DataPlan> DataPlans { get; set; }
    public DbSet<LogHistory> LogHistories { get; set; }

}
