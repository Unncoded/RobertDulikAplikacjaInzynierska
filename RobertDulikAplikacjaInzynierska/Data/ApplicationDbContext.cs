//brałem udział w projekcie z tym frameworkiem więc nie jest to AI
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RobertDulikAplikacjaInzynierska.Data;
using RobertDulikAplikacjaInzynierska.Data.Models;
public class ApplicationDbContext : IdentityDbContext<ApplicationUser> //12.12.2026 wbudowany copilot znalazł tą linijkę do zmiany core identity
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
        modelBuilder.Entity<Promotor>().HasData(new Promotor { Id = "222222", Imie = "Testowy", Nazwisko = "Promotor", Mail = null }); //placeholder dla nowo utworzonych, bezpańskich studenów
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Praca>()
            .HasOne(p => p.Student)
            .WithOne(s => s.Praca)
            .HasForeignKey<Praca>(p => p.IndeksStudenta);

        modelBuilder.Entity<Praca>()
            .HasOne(p => p.Promotor)
            .WithMany(p => p.Prace)
            .HasForeignKey(p => p.PromotorId)
            .IsRequired(false);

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
            .HasForeignKey(k => k.PromotorId)
            .IsRequired(false);

        modelBuilder.Entity<Komentarz>()
            .HasOne(k => k.Student)
            .WithMany()
            .HasForeignKey(k => k.IndeksStudenta)
            .IsRequired(false);

        modelBuilder.Entity<WersjaPracy>()
            .HasIndex(w => new { w.PracaId, w.NumerWersji })
            .IsUnique();
    }
}
