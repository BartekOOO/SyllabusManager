namespace Syllabus.Api.Enums
{
    /// <summary>Określa etap życia sylabusa.</summary>
    public enum SyllabusStatus
    {
        /// <summary>Wersja robocza sylabusa.</summary>
        Draft = 0,
        /// <summary>Sylabus dostępny dla studentów.</summary>
        Published = 1,
        /// <summary>Nieaktualny sylabus zachowany do odczytu.</summary>
        Archived = 2
    }
}
