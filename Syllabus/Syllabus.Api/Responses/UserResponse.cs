using Syllabus.Api.Enums;

namespace Syllabus.Api.Responses;

public sealed record UserResponse(int Id, string FirstName, string LastName, string Email, UserRole Role);
