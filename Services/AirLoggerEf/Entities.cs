using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace labs_prog.Services.AirLoggerEf
{
    // Сущности построены по ER-диаграмме AirLogger (Code First). Названия полей сохранены как на диаграмме.

    public class Student
    {
        [Key] public int Id_Student { get; set; }
        [Required, MaxLength(50)] public string FirstName { get; set; }
        [Required, MaxLength(50)] public string LastName { get; set; }
        [MaxLength(20)] public string Id_Group { get; set; }

        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
        public virtual ICollection<ReportLabWork> ReportLabWorks { get; set; } = new List<ReportLabWork>();
        public virtual ICollection<AnalisReport> AnalisReports { get; set; } = new List<AnalisReport>();
        public virtual ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
    }

    public class Professor
    {
        [Key] public int Id_Professor { get; set; }
        [Required, MaxLength(50)] public string FirstName { get; set; }
        [Required, MaxLength(50)] public string LastName { get; set; }
        [MaxLength(100)] public string Id_Department { get; set; }

        public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
        public virtual ICollection<Materials> Materials { get; set; } = new List<Materials>();
        public virtual ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
    }

    public class Project
    {
        [Key] public int Id_Project { get; set; }
        public int Id_Student { get; set; }
        [ForeignKey("Id_Student")] public virtual Student Student { get; set; }
        [Required, MaxLength(100)] public string ProjectName { get; set; }
        [MaxLength(30)] public string VersionProject { get; set; }
        [MaxLength(260)] public string CatalogName { get; set; }

        public virtual ICollection<ReportLabWork> ReportLabWorks { get; set; } = new List<ReportLabWork>();
        public virtual ICollection<AnalisReport> AnalisReports { get; set; } = new List<AnalisReport>();
        public virtual ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
    }

    public class ReportLabWork
    {
        [Key] public int Id_ReportLW { get; set; }
        [Required, MaxLength(150)] public string TitleReportLW { get; set; }
        public DateTime DateReportLW { get; set; }
        [MaxLength(30)] public string VersionReportLW { get; set; }
        public int Id_Project { get; set; }
        [ForeignKey("Id_Project")] public virtual Project Project { get; set; }
        public int Id_Student { get; set; }
        [ForeignKey("Id_Student")] public virtual Student Student { get; set; }

        public virtual ICollection<ArchiveReportLW> ArchiveReportLWs { get; set; } = new List<ArchiveReportLW>();
    }

    public class ArchiveReportLW
    {
        [Key] public int Id_ArchiveReportLW { get; set; }
        [MaxLength(260)] public string CatalogName { get; set; }
        public DateTime DateToSaveReportLW { get; set; }
        public int Id_ReportLW { get; set; }
        [ForeignKey("Id_ReportLW")] public virtual ReportLabWork ReportLabWork { get; set; }
    }

    public class Task
    {
        [Key] public int Id_Task { get; set; }
        public int Id_Professor { get; set; }
        [ForeignKey("Id_Professor")] public virtual Professor Professor { get; set; }
        [Required, MaxLength(150)] public string TaskName { get; set; }
        public DateTime Deadline { get; set; }
        public string ContextTask { get; set; }

        public virtual ICollection<AnalisReport> AnalisReports { get; set; } = new List<AnalisReport>();
        public virtual ICollection<Materials> Materials { get; set; } = new List<Materials>();
        public virtual ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
    }

    public class AnalisReport
    {
        [Key] public int Id_AnReport { get; set; }
        [Required, MaxLength(150)] public string TitleAnReport { get; set; }
        [MaxLength(50)] public string TypeAnReport { get; set; }
        public int Id_Student { get; set; }
        [ForeignKey("Id_Student")] public virtual Student Student { get; set; }
        public int Id_Project { get; set; }
        [ForeignKey("Id_Project")] public virtual Project Project { get; set; }
        public int Id_Task { get; set; }
        [ForeignKey("Id_Task")] public virtual Task Task { get; set; }
        public string ContextAnReport { get; set; }
    }

    public class Materials
    {
        [Key] public int Id_Material { get; set; }
        public int Id_Task { get; set; }
        [ForeignKey("Id_Task")] public virtual Task Task { get; set; }
        public int Id_Professor { get; set; }
        [ForeignKey("Id_Professor")] public virtual Professor Professor { get; set; }
        [MaxLength(260)] public string CatalogName { get; set; }
    }

    public class UserException
    {
        [Key] public int Id { get; set; }
        public string Message { get; set; }
        public string TargetSite { get; set; }
        public DateTime DateTimeExc { get; set; }
        public int IndexForm { get; set; }

        public virtual ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
    }

    public class Standart
    {
        [Key] public int Id_Standart { get; set; }
        [MaxLength(100)] public string Type_Standart { get; set; }
        [MaxLength(100)] public string OwnerStandart { get; set; }
        public DateTime DataPublicStandart { get; set; }
        [MaxLength(500)] public string URL_Standart { get; set; }

        public virtual ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    }

    public class Incident
    {
        [Key] public int Id_Incident { get; set; }
        public int IndexForm { get; set; }
        public DateTime DataTimeIncident { get; set; }
        public string ContextIncident { get; set; }
        public int Id_Standart { get; set; }
        [ForeignKey("Id_Standart")] public virtual Standart Standart { get; set; }

        public virtual ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
    }

    /// <summary>Метаданные записи журнала. Связи с остальными сущностями необязательны, поэтому
    /// исключение можно записать в UserException без полного контекста.</summary>
    public class MetaData
    {
        [Key] public int Id_MetaData { get; set; }

        public int? Id_Professor { get; set; }
        [ForeignKey("Id_Professor")] public virtual Professor Professor { get; set; }
        public int? Id_Task { get; set; }
        [ForeignKey("Id_Task")] public virtual Task Task { get; set; }
        public int? Id_Student { get; set; }
        [ForeignKey("Id_Student")] public virtual Student Student { get; set; }
        public int? Id_Project { get; set; }
        [ForeignKey("Id_Project")] public virtual Project Project { get; set; }

        /// <summary>На диаграмме поле «Id (FK)»: ссылка на UserException.</summary>
        public int? Id_Exception { get; set; }
        [ForeignKey("Id_Exception")] public virtual UserException UserException { get; set; }
        public int? Id_Incident { get; set; }
        [ForeignKey("Id_Incident")] public virtual Incident Incident { get; set; }

        public int IndexReplice1 { get; set; }
        public int IndexReplice2 { get; set; }
        public bool HasTextLog { get; set; }

        /// <summary>Связь «Replicate» (рекурсивная).</summary>
        public int? Id_ParentMetaData { get; set; }
        [ForeignKey("Id_ParentMetaData")] public virtual MetaData ParentMetaData { get; set; }
        [InverseProperty("ParentMetaData")]
        public virtual ICollection<MetaData> Replicas { get; set; } = new List<MetaData>();
    }
}
