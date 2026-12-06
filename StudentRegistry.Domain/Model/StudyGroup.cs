using System.ComponentModel.DataAnnotations;
using StudentRegistry.Domain.Contracts;

namespace StudentRegistry.Domain.Model;

public sealed class StudyGroup : CatalogEntity
{
    public string Code { get; private set; } = "";
    public string ProgramName { get; private set; } = "";
    public int AdmissionYear { get; private set; }
    public ICollection<Student> Students { get; } = new List<Student>();

    private StudyGroup() { }

    public StudyGroup(StudyGroupInput input) : base(Guid.NewGuid()) => Revise(input);

    public void Revise(StudyGroupInput input)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
        Code = input.Code.Trim().ToUpperInvariant();
        ProgramName = input.ProgramName.Trim();
        AdmissionYear = input.AdmissionYear;
    }
}
