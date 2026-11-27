using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RobertDulikAplikacjaInzynierska.Data.Models;

//brałem udział w projekcie z tym frameworkiem więc nie jest to AI
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Promotor> Promotorzy => Set<Promotor>();
    public DbSet<Student> Studenci => Set<Student>();
    public DbSet<Praca> Prace => Set<Praca>();
    public DbSet<WersjaPracy> WersjePracy => Set<WersjaPracy>();
    public DbSet<Komentarz> Komentarze => Set<Komentarz>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Praca>()
            .HasOne(p => p.Student)
            .WithMany(s => s.Prace)
            .HasForeignKey(p => p.IndeksStudenta);

        modelBuilder.Entity<Praca>()
            .HasOne(p => p.Promotor)
            .WithMany(p => p.Prace)
            .HasForeignKey(p => p.PromotorId);

        modelBuilder.Entity<WersjaPracy>()
            .HasOne(w => w.Praca)
            .WithMany(p => p.Wersje)
            .HasForeignKey(w => w.PracaId);

        modelBuilder.Entity<Komentarz>()
            .HasOne(k => k.WersjaPracy)
            .WithMany(w => w.Komentarze)
            .HasForeignKey(k => k.WersjaPracyId);

        modelBuilder.Entity<Komentarz>()
            .HasOne(k => k.Promotor)
            .WithMany()
            .HasForeignKey(k => k.PromotorId);

        modelBuilder.Entity<Komentarz>()
            .HasOne(k => k.Student)
            .WithMany()
            .HasForeignKey(k => k.IndeksStudenta);

        modelBuilder.Entity<WersjaPracy>()
            .HasIndex(w => new { w.PracaId, w.NumerWersji })
            .IsUnique();
    }
}
