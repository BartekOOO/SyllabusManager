using Syllabus.Web.Enums;

namespace Syllabus.Web.Responses;

public sealed record UserResponse(int Id, string FirstName, string LastName, string Email, UserRole Role);
