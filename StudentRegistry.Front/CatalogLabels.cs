using StudentRegistry.Domain.Model;

namespace StudentRegistry.Front;

public static class CatalogLabels
{
    public static string Text(this StudentStatus value) => value switch
    {
        StudentStatus.Active => "Обучается",
        StudentStatus.AcademicLeave => "Академический отпуск",
        StudentStatus.Graduated => "Выпустился",
        StudentStatus.Withdrawn => "Отчислен",
        _ => "Не указан"
    };
}
