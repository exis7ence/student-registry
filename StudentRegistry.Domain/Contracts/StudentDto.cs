using System.ComponentModel.DataAnnotations;
using StudentRegistry.Domain.Model;

namespace StudentRegistry.Domain.Contracts;

public sealed class StudentInput : IValidatableObject
{
    [Display(Name = "Номер личного дела")]
    [Required, StringLength(24), RegularExpression(@"\s*[A-Za-z0-9][A-Za-z0-9-]*\s*", ErrorMessage = "Используйте латинские буквы, цифры и дефис.")]
    public string RecordNumber { get; set; } = "";

    [Display(Name = "ФИО")]
    [Required, StringLength(150)]
    public string FullName { get; set; } = "";

    [Display(Name = "Электронная почта")]
    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = "";

    [Display(Name = "Телефон")]
    [Required, RegularExpression(@"^\+?[0-9][0-9 ()-]{5,29}$", ErrorMessage = "Укажите телефон цифрами в международном или местном формате.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Оконченное учебное заведение")]
    [Required, StringLength(160)]
    public string PreviousSchool { get; set; } = "";

    [Display(Name = "Документ или квалификация")]
    [Required, StringLength(120)]
    public string Qualification { get; set; } = "";

    [Display(Name = "Год окончания")]
    [Range(1900, 2100, ErrorMessage = "Укажите год от 1900 до 2100.")]
    public int GraduationYear { get; set; } = DateTime.Today.Year;

    [Display(Name = "Статус")]
    [EnumDataType(typeof(StudentStatus), ErrorMessage = "Выберите значение из списка.")]
    public StudentStatus Status { get; set; } = StudentStatus.Active;

    [Display(Name = "Учебная группа")]
    public Guid StudyGroupId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StudyGroupId == Guid.Empty)
            yield return new ValidationResult("Выберите учебную группу.", [nameof(StudyGroupId)]);
        if (GraduationYear > DateTime.Today.Year)
            yield return new ValidationResult("Год окончания предыдущего обучения ещё не наступил.", [nameof(GraduationYear)]);
    }
}

public sealed record StudentView(
    Guid Id,
    string RecordNumber,
    string FullName,
    string Email,
    string Phone,
    string PreviousSchool,
    string Qualification,
    int GraduationYear,
    StudentStatus Status,
    Guid StudyGroupId,
    string GroupCode)
{
    public StudentInput ToInput() => new()
    {
        RecordNumber = RecordNumber,
        FullName = FullName,
        Email = Email,
        Phone = Phone,
        PreviousSchool = PreviousSchool,
        Qualification = Qualification,
        GraduationYear = GraduationYear,
        Status = Status,
        StudyGroupId = StudyGroupId
    };
}
