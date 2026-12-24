using GymManagementSystem.DAL.Applications;
using GymManagementSystem.DAL.Data.Configurations;
using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagementSystem.DAL.Data.Context;

public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    public GymDbContext(DbContextOptions<GymDbContext> options):base(options)
    {
        
    }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()) ;
        modelBuilder.Entity<ApplicationUser>(eb =>
        {
            eb.Property(x=>x.FirstName).HasColumnType("varchar").HasMaxLength(50);
        });
        modelBuilder.Entity<ApplicationUser>(eb =>
        {
            eb.Property(x=>x.LastName).HasColumnType("varchar").HasMaxLength(50);
        });
    }

    public DbSet<Plan> Plans { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<HealthRecord> HealthRecords { get; set; }
    public DbSet<MemberSession> MemberSessions { get; set; }
    public DbSet<MemberShip> MemberShips { get; set; }
}
