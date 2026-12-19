using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class FieldOfStudyControllerTests : ControllerTestBase
{
	[Fact]
	public async Task FieldOfStudy_StudentCannotModifyFields()
	{
		// Arrange
		var row = SeedFieldOfStudy();
		var controller = AsTeacher(new FieldOfStudyController(db));
		var user = await db.Users.SingleAsync();
		user.Role = UserRole.Student;
		await db.SaveChangesAsync();

		// Act
		var create = await controller.Create(new CreateFieldOfStudyRequest { Name = "Matematyka" });
		var update = await controller.Update(row.Id, new UpdateFieldOfStudyRequest { Name = "Matematyka" });
		var delete = await controller.Delete(row.Id);

		// Assert
		foreach (var result in new[] { create.Result, update.Result, delete })
		{
			var forbidden = Assert.IsType<ObjectResult>(result);
			Assert.Equal(403, forbidden.StatusCode);
			Assert.NotEmpty(Assert.IsType<DefaultException>(forbidden.Value).Message);
		}
		Assert.Equal("Informatyka", (await db.FieldsOfStudy.AsNoTracking().SingleAsync()).Name);
	}

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany kierunek studiów.
	[Fact]
	public async Task FieldOfStudy_GetAll()
	{
		// Arrange
		var row = SeedFieldOfStudy();
		var controller = new FieldOfStudyController(db);

		// Act
		var result = await controller.GetAll();

		// Assert
		var item = Assert.Single(Ok(result));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Informatyka", item.Name);
	}

	// Sprawdza, czy kontroler zwraca właściwe dane kierunku studiów po ID.
	[Fact]
	public async Task FieldOfStudy_GetById()
	{
		// Arrange
		var row = SeedFieldOfStudy();
		var controller = new FieldOfStudyController(db);

		// Act
		var result = await controller.GetById(row.Id);

		// Assert
		var item = Ok(result);
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Informatyka", item.Name);
	}

	// Sprawdza, czy kontroler zapisuje w bazie kierunek studiów.
	[Fact]
	public async Task FieldOfStudy_Create()
	{
		// Arrange
		var controller = AsTeacher(new FieldOfStudyController(db));
		var request = new CreateFieldOfStudyRequest { Name = "Matematyka" };

		// Act
		var result = await controller.Create(request);

		// Assert
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.FieldsOfStudy.AsNoTracking().SingleAsync();
		Assert.Equal("Matematyka", saved.Name);
	}

	// Sprawdza, czy kontroler zapisuje zmianę nazwy kierunku na „Matematyka”.
	[Fact]
	public async Task FieldOfStudy_Update()
	{
		// Arrange
		var row = SeedFieldOfStudy();
		var controller = AsTeacher(new FieldOfStudyController(db));
		var request = new UpdateFieldOfStudyRequest { Name = "Matematyka" };

		// Act
		var result = await controller.Update(row.Id, request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.FieldsOfStudy.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal("Matematyka", saved.Name);
	}

	// Sprawdza, czy kontroler usuwa kierunek studiów z bazy i zwraca 204.
	[Fact]
	public async Task FieldOfStudy_Delete()
	{
		// Arrange
		var row = SeedFieldOfStudy();
		var controller = AsTeacher(new FieldOfStudyController(db));

		// Act
		var result = await controller.Delete(row.Id);

		// Assert
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.FieldsOfStudy.AnyAsync(x => x.Id == row.Id));
	}
}
