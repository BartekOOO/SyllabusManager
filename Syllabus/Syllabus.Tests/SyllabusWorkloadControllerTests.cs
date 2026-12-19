using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class SyllabusWorkloadControllerTests : ControllerTestBase
{
	// Sprawdza, czy lista zawiera dokładnie jedną zapisaną pozycję nakładu pracy.
	[Fact]
	public async Task SyllabusWorkload_GetAll()
	{
		// Arrange
		var row = SeedSyllabusWorkload();
		var controller = AsTeacher(new SyllabusWorkloadController(db));

		// Act
		var result = await controller.GetAll();

		// Assert
		var item = Assert.Single(Ok(result));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zwraca właściwe dane pozycji nakładu pracy po ID.
	[Fact]
	public async Task SyllabusWorkload_GetById()
	{
		// Arrange
		var row = SeedSyllabusWorkload();
		var controller = AsTeacher(new SyllabusWorkloadController(db));

		// Act
		var result = await controller.GetById(row.Id);

		// Assert
		var item = Ok(result);
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zapisuje w bazie pozycję nakładu pracy.
	[Fact]
	public async Task SyllabusWorkload_Create()
	{
		// Arrange
		var controller = AsTeacher(new SyllabusWorkloadController(db));
		var request = new CreateSyllabusWorkloadRequest
		{
			SyllabusId = SeedSyllabus().Id,
			Hours = 15,
			Activity = "Praca własna",
			StudyMode = FirstEnum(() => default(CreateSyllabusWorkloadRequest)!.StudyMode)
		};

		// Act
		var result = await controller.Create(request);

		// Assert
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.SyllabusWorkloads.AsNoTracking().SingleAsync();
		Assert.Equal(15m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler zapisuje zmianę nakładu pracy z 15 na 30 godzin.
	[Fact]
	public async Task SyllabusWorkload_Update()
	{
		// Arrange
		var row = SeedSyllabusWorkload();
		var controller = AsTeacher(new SyllabusWorkloadController(db));
		var request = new UpdateSyllabusWorkloadRequest
		{
			SyllabusId = row.SyllabusId,
			Hours = 30,
			Activity = "Praca własna",
			StudyMode = FirstEnum(() => default(UpdateSyllabusWorkloadRequest)!.StudyMode)
		};

		// Act
		var result = await controller.Update(row.Id, request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.SyllabusWorkloads.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal(30m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler usuwa pozycję nakładu pracy z bazy i zwraca 204.
	[Fact]
	public async Task SyllabusWorkload_Delete()
	{
		// Arrange
		var row = SeedSyllabusWorkload();
		var controller = AsTeacher(new SyllabusWorkloadController(db));

		// Act
		var result = await controller.Delete(row.Id);

		// Assert
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.SyllabusWorkloads.AnyAsync(x => x.Id == row.Id));
	}
}
