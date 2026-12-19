using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class SyllabusClassControllerTests : ControllerTestBase
{
	// Sprawdza, czy lista zawiera dokładnie jeden zapisany wpis dotyczący zajęć.
	[Fact]
	public async Task SyllabusClass_GetAll()
	{
		// Arrange
		var row = SeedSyllabusClass();
		var controller = AsTeacher(new SyllabusClassController(db));

		// Act
		var result = await controller.GetAll();

		// Assert
		var item = Assert.Single(Ok(result));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zwraca właściwe dane wpisu dotyczącego zajęć po ID.
	[Fact]
	public async Task SyllabusClass_GetById()
	{
		// Arrange
		var row = SeedSyllabusClass();
		var controller = AsTeacher(new SyllabusClassController(db));

		// Act
		var result = await controller.GetById(row.Id);

		// Assert
		var item = Ok(result);
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zapisuje w bazie wpis dotyczący zajęć.
	[Fact]
	public async Task SyllabusClass_Create()
	{
		// Arrange
		var controller = AsTeacher(new SyllabusClassController(db));
		var request = new CreateSyllabusClassRequest
		{
			SyllabusId = SeedSyllabus().Id,
			Hours = 15,
			Topics = "Wprowadzenie",
			ClassType = FirstEnum(() => default(CreateSyllabusClassRequest)!.ClassType),
			StudyMode = FirstEnum(() => default(CreateSyllabusClassRequest)!.StudyMode)
		};

		// Act
		var result = await controller.Create(request);

		// Assert
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.SyllabusClasses.AsNoTracking().SingleAsync();
		Assert.Equal(15m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler zapisuje zmianę liczby godzin zajęć z 15 na 30.
	[Fact]
	public async Task SyllabusClass_Update()
	{
		// Arrange
		var row = SeedSyllabusClass();
		var controller = AsTeacher(new SyllabusClassController(db));
		var request = new UpdateSyllabusClassRequest
		{
			SyllabusId = row.SyllabusId,
			Hours = 30,
			Topics = "Wprowadzenie",
			ClassType = FirstEnum(() => default(UpdateSyllabusClassRequest)!.ClassType),
			StudyMode = FirstEnum(() => default(UpdateSyllabusClassRequest)!.StudyMode)
		};

		// Act
		var result = await controller.Update(row.Id, request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.SyllabusClasses.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal(30m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler usuwa wpis dotyczący zajęć z bazy i zwraca 204.
	[Fact]
	public async Task SyllabusClass_Delete()
	{
		// Arrange
		var row = SeedSyllabusClass();
		var controller = AsTeacher(new SyllabusClassController(db));

		// Act
		var result = await controller.Delete(row.Id);

		// Assert
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.SyllabusClasses.AnyAsync(x => x.Id == row.Id));
	}
}
