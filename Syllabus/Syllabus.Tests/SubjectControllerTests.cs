using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class SubjectControllerTests : ControllerTestBase
{
	// Sprawdza, czy lista zawiera dokładnie jeden zapisany przedmiot.
	[Fact]
	public async Task Subject_GetAll()
	{
		// Arrange
		var row = SeedSubject();
		var controller = new SubjectController(db);

		// Act
		var result = await controller.GetAll();

		// Assert
		var item = Assert.Single(Ok(result));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Programowanie", item.NamePl);
	}

	// Sprawdza, czy kontroler zwraca właściwe dane przedmiotu po ID.
	[Fact]
	public async Task Subject_GetById()
	{
		// Arrange
		var row = SeedSubject();
		var controller = new SubjectController(db);

		// Act
		var result = await controller.GetById(row.Id);

		// Assert
		var item = Ok(result);
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Programowanie", item.NamePl);
	}

	// Sprawdza, czy kontroler zapisuje w bazie przedmiot.
	[Fact]
	public async Task Subject_Create()
	{
		// Arrange
		var controller = AsTeacher(new SubjectController(db));
		var request = new CreateSubjectRequest { Code = "INF02", NamePl = "Algorytmy", NameEn = "Programming" };

		// Act
		var result = await controller.Create(request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Subjects.AsNoTracking().SingleAsync();
		Assert.Equal("Algorytmy", saved.NamePl);
	}

	// Sprawdza, czy kontroler zapisuje zmianę nazwy przedmiotu na „Algorytmy”.
	[Fact]
	public async Task Subject_Update()
	{
		// Arrange
		var row = SeedSubject();
		var controller = AsTeacher(new SubjectController(db));
		var request = new CreateSubjectRequest { Code = "INF01", NamePl = "Algorytmy", NameEn = "Programming" };

		// Act
		var result = await controller.Update(row.Id, request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Subjects.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal("Algorytmy", saved.NamePl);
	}

	// Sprawdza, czy kontroler usuwa przedmiot z bazy i zwraca 204.
	[Fact]
	public async Task Subject_Delete()
	{
		// Arrange
		var row = SeedSubject();
		var controller = AsTeacher(new SubjectController(db));

		// Act
		var result = await controller.Delete(row.Id);

		// Assert
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.Subjects.AnyAsync(x => x.Id == row.Id));
	}
}
