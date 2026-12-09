namespace Syllabus.Api.Enums
{
    /// <summary>Określa rolę użytkownika i jego podstawowy zakres uprawnień.</summary>
    public enum UserRole
    {
        /// <summary>Użytkownik przeglądający opublikowane sylabusy.</summary>
        Student = 0,
        /// <summary>Nauczyciel tworzący i edytujący sylabusy.</summary>
        Teacher = 1,
        /// <summary>Administrator zarządzający całym systemem.</summary>
        Administrator = 2
    }
}
