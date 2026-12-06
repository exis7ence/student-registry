using System.ComponentModel.DataAnnotations;
using StudentRegistry.Domain.Contracts;

namespace StudentRegistry.Domain.Model;

public sealed class Student : CatalogEntity
{
    public string RecordNumber { get; private set; } = "";
    public string FullName { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string Phone { get; private set; } = "";
    public string PreviousSchool { get; private set; } = "";
    public string Qualification { get; private set; } = "";
    public int GraduationYear { get; private set; }
    public StudentStatus Status { get; private set; }
    public Guid StudyGroupId { get; private set; }
    public StudyGroup StudyGroup { get; private set; } = null!;

    private Student() { }

    public Student(StudentInput input) : base(Guid.NewGuid()) => Revise(input);

    public void Revise(StudentInput input)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
        RecordNumber = input.RecordNumber.Trim().ToUpperInvariant();
        FullName = input.FullName.Trim();
        Email = input.Email.Trim();
        Phone = input.Phone.Trim();
        PreviousSchool = input.PreviousSchool.Trim();
        Qualification = input.Qualification.Trim();
        GraduationYear = input.GraduationYear;
        Status = input.Status;
        StudyGroupId = input.StudyGroupId;
    }
}
