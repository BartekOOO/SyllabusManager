namespace Syllabus.Api
{
    /// <summary>Oznacza kontroler lub endpoint wymagający aktywnej sesji użytkownika.</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class SessionAuthorizeAttribute : Attribute
    {
    }
}
