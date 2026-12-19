using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;

namespace Syllabus.Api;

internal static class SyllabusVisibility
{
    public static IQueryable<Models.Syllabus> VisibleSyllabuses(this SyllabusDbContext db, HttpContext context)
    {
        int userId = (int)context.Items[SessionAuthorizationMiddleware.UserIdKey]!;
        return db.Syllabuses.Where(s => db.Users.Any(u => u.Id == userId &&
            (u.Role == UserRole.Teacher || u.Role == UserRole.Administrator ||
             s.Status == SyllabusStatus.Published)));
    }
}
