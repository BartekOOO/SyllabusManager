using Syllabus.Web.Enums;

namespace Syllabus.Web.Helpers
{
    public static class EnumLabels
    {
        private static readonly Dictionary<Enum, string> Labels = new()
        {
            [DegreeLevel.FirstCycle] = "Studia I stopnia",
            [DegreeLevel.SecondCycle] = "Studia II stopnia",
            [DegreeLevel.LongCycle] = "Jednolite studia magisterskie",

            [StudyProfile.Academic] = "Ogólnoakademicki",
            [StudyProfile.Practical] = "Praktyczny",

            [StudyMode.FullTime] = "Stacjonarne",
            [StudyMode.PartTime] = "Niestacjonarne",

            [SyllabusStatus.Draft] = "Wersja robocza",
            [SyllabusStatus.Published] = "Opublikowany",
            [SyllabusStatus.Archived] = "Zarchiwizowany",

            [ClassType.Lecture] = "Wykład",
            [ClassType.PracticalClasses] = "Ćwiczenia",
            [ClassType.Laboratory] = "Laboratorium",
            [ClassType.Project] = "Projekt",
            [ClassType.Seminar] = "Seminarium",
            [ClassType.Workshop] = "Warsztaty",
            [ClassType.Internship] = "Praktyka zawodowa",

            [LearningOutcomeCategory.Knowledge] = "Wiedza",
            [LearningOutcomeCategory.Skills] = "Umiejętności",
            [LearningOutcomeCategory.SocialCompetences] = "Kompetencje społeczne",

            [UserRole.Student] = "Student",
            [UserRole.Teacher] = "Nauczyciel",
            [UserRole.Administrator] = "Administrator"
        };

        public static string Label(Enum value)
        {
            // brak tłumaczenia, zostaje nazwa enuma
            return Labels.TryGetValue(value, out string? label) ? label : value.ToString();
        }

        // API zwraca enumy w sylabusie jako tekst, np. "FirstCycle"
        public static string Label<TEnum>(string? name) where TEnum : struct, Enum
        {
            return Enum.TryParse(name, out TEnum value) ? Label(value) : name ?? string.Empty;
        }
    }
}
