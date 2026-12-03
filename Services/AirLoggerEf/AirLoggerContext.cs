using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace labs_prog.Services.AirLoggerEf
{
    /// <summary>Контекст данных AirLogger (Entity Framework 6, Code First).</summary>
    public class AirLoggerContext : DbContext
    {
        public AirLoggerContext(string connectionString) : base(connectionString)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Professor> Professors { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ReportLabWork> ReportLabWorks { get; set; }
        public DbSet<ArchiveReportLW> ArchiveReportLWs { get; set; }
        public DbSet<Task> Tasks { get; set; }
        public DbSet<AnalisReport> AnalisReports { get; set; }
        public DbSet<Materials> MaterialItems { get; set; }
        public DbSet<MetaData> MetaDatas { get; set; }
        public DbSet<UserException> UserExceptions { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Standart> Standarts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Как и в ЛР2: удаление родителя с зависимыми записями запрещено (NO ACTION), без каскадов.
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
