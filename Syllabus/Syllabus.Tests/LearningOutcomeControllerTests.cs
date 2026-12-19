using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class LearningOutcomeControllerTests : ControllerTestBase
{
	// Sprawdza, czy lista zawiera dokładnie jeden zapisany efekt uczenia się.
	[Fact]
	public async Task LearningOutcome_GetAll()
	{
		// Arrange
		var row = SeedLearningOutcome();
		var controller = AsTeacher(new LearningOutcomeController(db));

		// Act
		var result = await controller.GetAll();

		// Assert
		var item = Assert.Single(Ok(result));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Wiedza", item.Description);
	}

	// Sprawdza, czy kontroler zwraca właściwe dane efektu uczenia się po ID.
	[Fact]
	public async Task LearningOutcome_GetById()
	{
		// Arrange
		var row = SeedLearningOutcome();
		var controller = AsTeacher(new LearningOutcomeController(db));

		// Act
		var result = await controller.GetById(row.Id);

		// Assert
		var item = Ok(result);
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Wiedza", item.Description);
	}

	// Sprawdza, czy kontroler zapisuje w bazie efekt uczenia się.
	[Fact]
	public async Task LearningOutcome_Create()
	{
		// Arrange
		var controller = AsTeacher(new LearningOutcomeController(db));
		var request = new CreateLearningOutcomeRequest
		{
			SyllabusId = SeedSyllabus().Id,
			Symbol = "W01",
			Description = "Wiedza",
			ProgramOutcomeCodes = "K_W01",
			VerificationMethod = "Egzamin",
			Category = FirstEnum(() => default(CreateLearningOutcomeRequest)!.Category)
		};

		// Act
		var result = await controller.Create(request);

		// Assert
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.LearningOutcomes.AsNoTracking().SingleAsync();
		Assert.Equal("Wiedza", saved.Description);
	}

	// Sprawdza, czy kontroler zapisuje nowy opis efektu uczenia się.
	[Fact]
	public async Task LearningOutcome_Update()
	{
		// Arrange
		var row = SeedLearningOutcome();
		var controller = AsTeacher(new LearningOutcomeController(db));
		var request = new UpdateLearningOutcomeRequest
		{
			SyllabusId = row.SyllabusId,
			Symbol = "W01",
			Description = "Nowy opis",
			ProgramOutcomeCodes = "K_W01",
			VerificationMethod = "Egzamin",
			Category = FirstEnum(() => default(UpdateLearningOutcomeRequest)!.Category)
		};

		// Act
		var result = await controller.Update(row.Id, request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.LearningOutcomes.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal("Nowy opis", saved.Description);
	}

	// Sprawdza, czy kontroler usuwa efekt uczenia się z bazy i zwraca 204.
	[Fact]
	public async Task LearningOutcome_Delete()
	{
		// Arrange
		var row = SeedLearningOutcome();
		var controller = AsTeacher(new LearningOutcomeController(db));

		// Act
		var result = await controller.Delete(row.Id);

		// Assert
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.LearningOutcomes.AnyAsync(x => x.Id == row.Id));
	}
}
