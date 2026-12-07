using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RobertDulikAplikacjaInzynierska.Data.Models;

//brałem udział w projekcie z tym frameworkiem więc nie jest to AI
using Microsoft.AspNetCore.Identity;
public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Promotor> Promotorzy { get; set; }
    public DbSet<Student> Studenci { get; set; }
    public DbSet<Praca> Prace { get; set; }
    public DbSet<WersjaPracy> WersjePracy { get; set; }
    public DbSet<Komentarz> Komentarze { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Promotor>().HasData
        (
            new Promotor {Id = 1,Imie = "Nieprzypisany",Nazwisko = "Promotor",Mail = null}
        );
        modelBuilder.Entity<Praca>()
            .HasOne(p => p.Student)
            .WithOne(s => s.Praca)
            .HasForeignKey<Praca>(p => p.IndeksStudenta);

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
