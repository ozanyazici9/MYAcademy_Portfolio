using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Context;

public class PortfolioContext : IdentityDbContext<AppUser>
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server =.\\SQLEXPRESS; Database = PortfolioDbNight; Trusted_Connection = True; TrustServerCertificate = True");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Identity tabloları için şart
        // varsa kendi Fluent API ayarların buraya
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PortfolioContext).Assembly);
    }

    public DbSet<Education> Educations { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Experience> Experiences { get; set; }
    public DbSet<About> Abouts { get; set; }
    public DbSet<Certificate> Certificates { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<Technology> Technologies { get; set; }
    public DbSet<HeroSection> HeroSections { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Resume> Resumes { get; set; }

}
