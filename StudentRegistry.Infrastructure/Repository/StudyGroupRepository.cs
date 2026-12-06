using System.Linq.Expressions;
using StudentRegistry.Domain.Contracts;
using StudentRegistry.Domain.Model;
using StudentRegistry.Infrastructure.Data;

namespace StudentRegistry.Infrastructure.Repository;

public sealed class StudyGroupRepository(CatalogContext context)
    : CatalogRepository<StudyGroup, StudyGroupInput, StudyGroupView>(context)
{
    protected override Expression<Func<StudyGroup, StudyGroupView>> Projection =>
        item => new StudyGroupView(
            item.Id,
            item.Code,
            item.ProgramName,
            item.AdmissionYear);

    protected override string Name(StudyGroupView item) => item.ProgramName;

    protected override bool Matches(StudyGroupView item, string search) =>
        Contains(item.Code, search) ||
        Contains(item.ProgramName, search);

    protected override StudyGroup CreateEntity(StudyGroupInput input) => new(input);

    protected override void Revise(StudyGroup entity, StudyGroupInput input) => entity.Revise(input);
}
