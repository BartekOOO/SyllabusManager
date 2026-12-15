using Syllabus.Web.Enums;

namespace Syllabus.Web.Helpers
{
    /// <summary>Zamienia wartości enumów na polskie nazwy pokazywane w interfejsie.</summary>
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

        /// <summary>Zwraca polską nazwę wartości enuma.</summary>
        public static string Label(Enum value)
        {
            return Labels.TryGetValue(value, out string? label) ? label : value.ToString();
        }

        /// <summary>Zwraca polską nazwę dla wartości, którą API przysłało jako tekst, np. "FirstCycle".</summary>
        public static string Label<TEnum>(string? name) where TEnum : struct, Enum
        {
            return Enum.TryParse(name, out TEnum value) ? Label(value) : name ?? string.Empty;
        }
    }
}
