using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StudentRegistry.Domain.Contracts;
using StudentRegistry.Domain.Model;
using StudentRegistry.Infrastructure.Data;

namespace StudentRegistry.Infrastructure.Repository;

public sealed class StudentRepository(CatalogContext context)
    : CatalogRepository<Student, StudentInput, StudentView>(context)
{
    protected override Expression<Func<Student, StudentView>> Projection =>
        item => new StudentView(
            item.Id,
            item.RecordNumber,
            item.FullName,
            item.Email,
            item.Phone,
            item.PreviousSchool,
            item.Qualification,
            item.GraduationYear,
            item.Status,
            item.StudyGroupId,
            item.StudyGroup.Code);

    protected override string Name(StudentView item) => item.FullName;

    protected override bool Matches(StudentView item, string search) =>
        Contains(item.FullName, search) ||
        Contains(item.RecordNumber, search) ||
        Contains(item.Email, search) ||
        Contains(item.Phone, search) ||
        Contains(item.PreviousSchool, search) ||
        Contains(item.GroupCode, search);

    protected override Student CreateEntity(StudentInput input) => new(input);

    protected override void Revise(Student entity, StudentInput input) => entity.Revise(input);

    protected override async Task ValidateReferenceAsync(StudentInput input, CancellationToken token)
    {
        if (!await Context.Groups.AnyAsync(item => item.Id == input.StudyGroupId, token))
            throw new InvalidReferenceException(nameof(input.StudyGroupId), "Учебная группа не найдена.");
    }
}
