using System.ComponentModel.DataAnnotations;
using StudentRegistry.Domain.Model;

namespace StudentRegistry.Domain.Contracts;

public sealed class StudyGroupInput
{
    [Display(Name = "Шифр группы")]
    [Required, StringLength(24), RegularExpression(@"\s*[A-Za-z0-9][A-Za-z0-9-]*\s*", ErrorMessage = "Используйте латинские буквы, цифры и дефис.")]
    public string Code { get; set; } = "";

    [Display(Name = "Образовательная программа")]
    [Required, StringLength(120)]
    public string ProgramName { get; set; } = "";

    [Display(Name = "Год набора")]
    [Range(1900, 2100, ErrorMessage = "Укажите год от 1900 до 2100.")]
    public int AdmissionYear { get; set; } = DateTime.Today.Year;

}

public sealed record StudyGroupView(
    Guid Id,
    string Code,
    string ProgramName,
    int AdmissionYear)
{
    public StudyGroupInput ToInput() => new()
    {
        Code = Code,
        ProgramName = ProgramName,
        AdmissionYear = AdmissionYear
    };
}
