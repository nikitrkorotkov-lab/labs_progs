using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLoggerWeb.Models;

public class Student
{
    [Key, Display(Name = "Код студента")] public int Id_Student { get; set; }
    [Display(Name = "Имя"), Required(ErrorMessage = "Укажите имя."), StringLength(50, ErrorMessage = "Не более 50 символов.")]
    public string FirstName { get; set; }
    [Display(Name = "Фамилия"), Required(ErrorMessage = "Укажите фамилию."), StringLength(50, ErrorMessage = "Не более 50 символов.")]
    public string LastName { get; set; }
    [Display(Name = "Группа"), StringLength(20, ErrorMessage = "Не более 20 символов.")]
    public string Id_Group { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<ReportLabWork> ReportLabWorks { get; set; } = new List<ReportLabWork>();
    public ICollection<AnalisReport> AnalisReports { get; set; } = new List<AnalisReport>();
    public ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
}

public class Professor
{
    [Key, Display(Name = "Код преподавателя")] public int Id_Professor { get; set; }
    [Display(Name = "Имя"), Required, StringLength(50)] public string FirstName { get; set; }
    [Display(Name = "Фамилия"), Required, StringLength(50)] public string LastName { get; set; }
    [Display(Name = "Кафедра"), StringLength(100)] public string Id_Department { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<Materials> Materials { get; set; } = new List<Materials>();
    public ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
}

public class Project
{
    [Key, Display(Name = "Код проекта")] public int Id_Project { get; set; }
    public int Id_Student { get; set; }
    [ForeignKey("Id_Student"), Display(Name = "Студент")] public Student Student { get; set; }
    [Display(Name = "Название проекта"), Required, StringLength(100)] public string ProjectName { get; set; }
    [Display(Name = "Версия"), StringLength(30)] public string VersionProject { get; set; }
    [Display(Name = "Каталог"), StringLength(260)] public string CatalogName { get; set; }

    public ICollection<ReportLabWork> ReportLabWorks { get; set; } = new List<ReportLabWork>();
    public ICollection<AnalisReport> AnalisReports { get; set; } = new List<AnalisReport>();
    public ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
}

public class ReportLabWork
{
    [Key, Display(Name = "Код отчета")] public int Id_ReportLW { get; set; }

    [Display(Name = "Название отчета")]
    [Required(ErrorMessage = "Укажите название отчета.")]
    [StringLength(150, ErrorMessage = "Не более 150 символов.")]
    public string TitleReportLW { get; set; }

    [Display(Name = "Дата отчета")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime DateReportLW { get; set; }

    [Display(Name = "Версия отчета")]
    [StringLength(30, ErrorMessage = "Не более 30 символов.")]
    public string VersionReportLW { get; set; }

    [Display(Name = "Проект")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите проект.")]
    public int Id_Project { get; set; }
    [ForeignKey("Id_Project")] public Project Project { get; set; }

    [Display(Name = "Студент")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите студента.")]
    public int Id_Student { get; set; }
    [ForeignKey("Id_Student")] public Student Student { get; set; }

    public ICollection<ArchiveReportLW> ArchiveReportLWs { get; set; } = new List<ArchiveReportLW>();
}

public class ArchiveReportLW
{
    [Key, Display(Name = "Код записи архива")] public int Id_ArchiveReportLW { get; set; }
    [Display(Name = "Каталог архива"), StringLength(260)] public string CatalogName { get; set; }
    [Display(Name = "Дата сохранения")] public DateTime DateToSaveReportLW { get; set; }
    public int Id_ReportLW { get; set; }
    [ForeignKey("Id_ReportLW")] public ReportLabWork ReportLabWork { get; set; }
}

[Table("Task")]
public class TaskItem
{
    [Key, Display(Name = "Код задачи")] public int Id_Task { get; set; }
    public int Id_Professor { get; set; }
    [ForeignKey("Id_Professor")] public Professor Professor { get; set; }
    [Display(Name = "Название задачи"), Required, StringLength(150)] public string TaskName { get; set; }
    [Display(Name = "Срок сдачи")] public DateTime Deadline { get; set; }
    [Display(Name = "Описание")] public string ContextTask { get; set; }

    public ICollection<AnalisReport> AnalisReports { get; set; } = new List<AnalisReport>();
    public ICollection<Materials> Materials { get; set; } = new List<Materials>();
    public ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
}

public class AnalisReport
{
    [Key, Display(Name = "Код аналитического отчета")] public int Id_AnReport { get; set; }
    [Display(Name = "Название"), Required, StringLength(150)] public string TitleAnReport { get; set; }
    [Display(Name = "Тип"), StringLength(50)] public string TypeAnReport { get; set; }
    public int Id_Student { get; set; }
    [ForeignKey("Id_Student")] public Student Student { get; set; }
    public int Id_Project { get; set; }
    [ForeignKey("Id_Project")] public Project Project { get; set; }
    public int Id_Task { get; set; }
    [ForeignKey("Id_Task")] public TaskItem Task { get; set; }
    [Display(Name = "Содержание")] public string ContextAnReport { get; set; }
}

public class Materials
{
    [Key, Display(Name = "Код материала")] public int Id_Material { get; set; }
    public int Id_Task { get; set; }
    [ForeignKey("Id_Task")] public TaskItem Task { get; set; }
    public int Id_Professor { get; set; }
    [ForeignKey("Id_Professor")] public Professor Professor { get; set; }
    [Display(Name = "Каталог материалов"), StringLength(260)] public string CatalogName { get; set; }
}

public class UserException
{
    [Key, Display(Name = "Код")] public int Id { get; set; }

    [Display(Name = "Сообщение")]
    [Required(ErrorMessage = "Укажите сообщение исключения.")]
    public string Message { get; set; }

    [Display(Name = "Место возникновения (метод)")]
    public string TargetSite { get; set; }

    [Display(Name = "Дата и время")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime DateTimeExc { get; set; }

    [Display(Name = "Номер формы")]
    [Range(0, 1000, ErrorMessage = "Номер формы должен быть от 0 до 1000.")]
    public int IndexForm { get; set; }

    public ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
}

public class Standart
{
    [Key, Display(Name = "Код стандарта")] public int Id_Standart { get; set; }
    [Display(Name = "Стандарт"), StringLength(100)] public string Type_Standart { get; set; }
    [Display(Name = "Организация"), StringLength(100)] public string OwnerStandart { get; set; }
    [Display(Name = "Дата публикации")] public DateTime DataPublicStandart { get; set; }
    [Display(Name = "Ссылка"), StringLength(500)] public string URL_Standart { get; set; }

    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
}

public class Incident
{
    [Key, Display(Name = "Код инцидента")] public int Id_Incident { get; set; }
    [Display(Name = "Номер формы")] public int IndexForm { get; set; }
    [Display(Name = "Дата и время")] public DateTime DataTimeIncident { get; set; }
    [Display(Name = "Описание")] public string ContextIncident { get; set; }
    public int Id_Standart { get; set; }
    [ForeignKey("Id_Standart")] public Standart Standart { get; set; }

    public ICollection<MetaData> MetaDatas { get; set; } = new List<MetaData>();
}

public class MetaData
{
    [Key] public int Id_MetaData { get; set; }

    public int? Id_Professor { get; set; }
    [ForeignKey("Id_Professor")] public Professor Professor { get; set; }
    public int? Id_Task { get; set; }
    [ForeignKey("Id_Task")] public TaskItem Task { get; set; }
    public int? Id_Student { get; set; }
    [ForeignKey("Id_Student")] public Student Student { get; set; }
    public int? Id_Project { get; set; }
    [ForeignKey("Id_Project")] public Project Project { get; set; }
    public int? Id_Exception { get; set; }
    [ForeignKey("Id_Exception")] public UserException UserException { get; set; }
    public int? Id_Incident { get; set; }
    [ForeignKey("Id_Incident")] public Incident Incident { get; set; }

    public int IndexReplice1 { get; set; }
    public int IndexReplice2 { get; set; }
    public bool HasTextLog { get; set; }

    public int? Id_ParentMetaData { get; set; }
    [ForeignKey("Id_ParentMetaData")] public MetaData ParentMetaData { get; set; }
    [InverseProperty("ParentMetaData")]
    public ICollection<MetaData> Replicas { get; set; } = new List<MetaData>();
}
