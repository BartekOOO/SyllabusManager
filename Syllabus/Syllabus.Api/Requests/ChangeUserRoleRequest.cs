using Syllabus.Api.Enums;

namespace Syllabus.Api.Requests;

public sealed record ChangeUserRoleRequest(UserRole? Role);
