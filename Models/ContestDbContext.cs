using Microsoft.EntityFrameworkCore;
namespace ContestSystem;

public class ContestDbContext : DbContext
{
    public ContestDbContext()
    {
    }

    public ContestDbContext(DbContextOptions<ContestDbContext> options)
        : base(options)
    {
    }
    public virtual DbSet<ParticipantsModels> TbParticipants { get; set; }
    public virtual DbSet<WinnersModels> TbWinners { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {

        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WinnersModels>(entity =>
        {
          entity.HasOne(p=>p.TbParticipants).WithMany(w=>w.TbWinners).HasForeignKey(a=>a.ParticipantId);  
        });

         modelBuilder.Entity<ParticipantsModels>().HasIndex(p=>p.Email).IsUnique();
    }


    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<string>().HaveMaxLength(200);
        configurationBuilder.Properties<decimal>().HaveColumnType("decimal(8,2)");
        configurationBuilder.Properties<DateTime>().HaveColumnType("DateTime");
    }
}
