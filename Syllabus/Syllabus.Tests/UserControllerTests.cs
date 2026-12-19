using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class UserControllerTests : ControllerTestBase
{
	private static RegisterUserRequest Registration() => new()
	{
		Email = "test@example.com",
		Password = "TestoweHaslo123!",
		FirstName = "Jan",
		LastName = "Kowalski"
	};

	[Fact]
	public async Task AdministratorCanSwitchStudentAndTeacherRoles()
	{
		var controller = AsTeacher(new UserController(db));
		var admin = await db.Users.SingleAsync();
		admin.Role = UserRole.Administrator;
		await db.SaveChangesAsync();
		await controller.Register(Registration());

		var student = Assert.Single(Ok(await controller.GetUsers()));
		Assert.Equal(UserRole.Student, student.Role);
		var promoted = Ok(await controller.ChangeRole(student.Id, new(UserRole.Teacher)));
		Assert.Equal(UserRole.Teacher, promoted.Role);
		Assert.Equal(UserRole.Teacher, Assert.Single(Ok(await controller.GetUsers())).Role);
		var demoted = Ok(await controller.ChangeRole(student.Id, new(UserRole.Student)));
		Assert.Equal(UserRole.Student, demoted.Role);
		Assert.Equal(UserRole.Student, Assert.Single(Ok(await controller.GetUsers())).Role);
	}

	[Theory]
	[InlineData(UserRole.Student)]
	[InlineData(UserRole.Teacher)]
	public async Task NonAdminCannotListAccountsOrChangeRoles(UserRole role)
	{
		var controller = AsTeacher(new UserController(db));
		var user = await db.Users.SingleAsync();
		user.Role = role;
		await db.SaveChangesAsync();
		var target = role == UserRole.Student ? UserRole.Teacher : UserRole.Student;

		Assert.Equal(403, Assert.IsType<StatusCodeResult>((await controller.GetUsers()).Result).StatusCode);
		var result = await controller.ChangeRole(user.Id, new(target));
		Assert.Equal(403, Assert.IsType<StatusCodeResult>(result.Result).StatusCode);
		Assert.Equal(role, (await db.Users.AsNoTracking().SingleAsync()).Role);
	}

	[Fact]
	public async Task AdministratorRoleCanOnlyBeChangedInDatabase()
	{
		var controller = AsTeacher(new UserController(db));
		var admin = await db.Users.SingleAsync();
		admin.Role = UserRole.Administrator;
		await db.SaveChangesAsync();
		await controller.Register(Registration());
		var student = Assert.Single(Ok(await controller.GetUsers()));

		foreach (var invalid in new UserRole?[] { null, UserRole.Administrator, (UserRole)99 })
			Assert.IsType<BadRequestObjectResult>((await controller.ChangeRole(student.Id, new(invalid))).Result);
		var demoteAdmin = await controller.ChangeRole(admin.Id, new(UserRole.Teacher));
		Assert.Equal(403, Assert.IsType<ObjectResult>(demoteAdmin.Result).StatusCode);
		Assert.IsType<NotFoundObjectResult>((await controller.ChangeRole(999, new(UserRole.Student))).Result);
		Assert.Equal(UserRole.Administrator, Ok(await controller.GetRole()));
		Assert.Equal(UserRole.Student, Assert.Single(Ok(await controller.GetUsers())).Role);
	}

	// Sprawdza, czy rejestracja zapisuje użytkownika z rolą studenta i zahaszowanym hasłem.
	[Fact]
	public async Task User_Register()
	{
		// Arrange
		var controller = new UserController(db);
		var request = Registration();

		// Act
		var result = await controller.Register(request);

		// Assert
		var ok = Assert.IsType<OkObjectResult>(result);
		db.ChangeTracker.Clear();
		var user = Assert.Single(await db.Users.ToListAsync());
		Assert.Equal(user.Id, Assert.IsType<int>(ok.Value));
		Assert.Equal(request.Email, user.Email);
		Assert.Equal(UserRole.Student, user.Role);
		Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
		Assert.NotEqual(request.Password, user.PasswordHash);
	}

	// Sprawdza, czy poprawne logowanie zwraca identyfikator sesji w formacie GUID.
	[Fact]
	public async Task User_Login()
	{
		// Arrange
		var controller = new UserController(db);
		var request = Registration();
		await controller.Register(request);
		var login = new LoginRequest { Email = request.Email, Password = request.Password };

		// Act
		var result = await controller.Login(login);

		// Assert
		var ok = Assert.IsType<OkObjectResult>(result);
		var session = Assert.IsType<string>(ok.Value);
		Assert.True(Guid.TryParse(session, out _));
	}
}
