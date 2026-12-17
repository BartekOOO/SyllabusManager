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

	// Sprawdza, czy rejestracja zapisuje użytkownika z rolą nauczyciela i zahaszowanym hasłem.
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
		Assert.Equal(UserRole.Teacher, user.Role);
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
