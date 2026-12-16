using AirLoggerWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AirLoggerWeb.Data;

public class AirLoggerDbContext : DbContext
{
    public AirLoggerDbContext(DbContextOptions<AirLoggerDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Professor> Professors => Set<Professor>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ReportLabWork> ReportLabWorks => Set<ReportLabWork>();
    public DbSet<ArchiveReportLW> ArchiveReportLWs => Set<ArchiveReportLW>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<AnalisReport> AnalisReports => Set<AnalisReport>();
    public DbSet<Materials> MaterialItems => Set<Materials>();
    public DbSet<MetaData> MetaDatas => Set<MetaData>();
    public DbSet<UserException> UserExceptions => Set<UserException>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<Standart> Standarts => Set<Standart>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<Student>().ToTable(DbTableResolver.For("Student"));
        mb.Entity<Professor>().ToTable(DbTableResolver.For("Professor"));
        mb.Entity<Project>().ToTable(DbTableResolver.For("Project"));
        mb.Entity<ReportLabWork>().ToTable(DbTableResolver.For("ReportLabWork"));
        mb.Entity<ArchiveReportLW>().ToTable(DbTableResolver.For("ArchiveReportLW"));
        mb.Entity<TaskItem>().ToTable(DbTableResolver.For("Task"));
        mb.Entity<AnalisReport>().ToTable(DbTableResolver.For("AnalisReport"));
        mb.Entity<Materials>().ToTable(DbTableResolver.For("Materials"));
        mb.Entity<MetaData>().ToTable(DbTableResolver.For("MetaData"));
        mb.Entity<UserException>().ToTable(DbTableResolver.For("UserException"));
        mb.Entity<Incident>().ToTable(DbTableResolver.For("Incident"));
        mb.Entity<Standart>().ToTable(DbTableResolver.For("Standart"));

        // Как и в ЛР3: удаление записи, на которую есть ссылки, запрещено (без каскадов).
        foreach (var fk in mb.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
