using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Requests;
using Xunit;

namespace Syllabus.Tests;

public class SyllabusControllerTests : ControllerTestBase
{
	private static CreateSyllabusRequest CreateData(int subjectId, int fieldId) => new()
	{
		SubjectId = subjectId,
		FieldOfStudyId = fieldId,
		Semester = 1,
		DegreeLevel = FirstEnum(() => default(CreateSyllabusRequest)!.DegreeLevel),
		StudyProfile = FirstEnum(() => default(CreateSyllabusRequest)!.StudyProfile),
		OrganizationalUnit = "Instytut Informatyki",
		TeachingLanguage = "polski",
		AcademicYear = "2026/2027",
		EctsCredits = 5,
		IsElective = false,
		InstructorsDescription = "Nauczyciel",
		Objectives = "Nauka programowania",
		Prerequisites = "Brak",
		TeachingMethods = "Wykład",
		AssessmentRules = "Zaliczenie",
		BasicLiterature = "Podręcznik",
		AdditionalLiterature = "Brak",
		Remarks = "Brak"
	};

	private static UpdateSyllabusRequest UpdateData(int subjectId, int fieldId) => new()
	{
		SubjectId = subjectId,
		FieldOfStudyId = fieldId,
		Semester = 2,
		DegreeLevel = FirstEnum(() => default(UpdateSyllabusRequest)!.DegreeLevel),
		StudyProfile = FirstEnum(() => default(UpdateSyllabusRequest)!.StudyProfile),
		OrganizationalUnit = "Instytut Informatyki",
		TeachingLanguage = "polski",
		AcademicYear = "2026/2027",
		EctsCredits = 5,
		IsElective = false,
		InstructorsDescription = "Nauczyciel",
		Objectives = "Nauka programowania",
		Prerequisites = "Brak",
		TeachingMethods = "Wykład",
		AssessmentRules = "Zaliczenie",
		BasicLiterature = "Podręcznik",
		AdditionalLiterature = "Brak",
		Remarks = "Brak"
	};

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany sylabus.
	[Fact]
	public async Task Syllabus_GetAll()
	{
		// Arrange
		var row = SeedSyllabus();
		var controller = new SyllabusController(db);

		// Act
		var result = await controller.GetAll();

		// Assert
		var item = Assert.Single(Ok(result));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(1m, Convert.ToDecimal(item.Semester));
	}

	// Sprawdza, czy kontroler zwraca właściwe dane sylabusa po ID.
	[Fact]
	public async Task Syllabus_GetById()
	{
		// Arrange
		var row = SeedSyllabus();
		var controller = new SyllabusController(db);

		// Act
		var result = await controller.GetById(row.Id);

		// Assert
		var item = Ok(result);
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(1m, Convert.ToDecimal(item.Semester));
	}

	// Sprawdza, czy kontroler zapisuje w bazie sylabus.
	[Fact]
	public async Task Syllabus_Create()
	{
		// Arrange
		var controller = AsTeacher(new SyllabusController(db));
		var request = CreateData(SeedSubject().Id, SeedFieldOfStudy().Id);

		// Act
		var result = await controller.Create(request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Syllabuses.AsNoTracking().SingleAsync();
		Assert.Equal(1m, Convert.ToDecimal(saved.Semester));
	}

	// Sprawdza, czy kontroler zapisuje zmianę semestru z pierwszego na drugi.
	[Fact]
	public async Task Syllabus_Update()
	{
		// Arrange
		var row = SeedSyllabus();
		var controller = AsTeacher(new SyllabusController(db));
		var request = UpdateData(row.SubjectId, row.FieldOfStudyId);

		// Act
		var result = await controller.Update(row.Id, request);

		// Assert
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Syllabuses.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal(2m, Convert.ToDecimal(saved.Semester));
	}

	// Sprawdza, czy kontroler usuwa sylabus z bazy i zwraca 204.
	[Fact]
	public async Task Syllabus_Delete()
	{
		// Arrange
		var row = SeedSyllabus();
		var controller = AsTeacher(new SyllabusController(db));

		// Act
		var result = await controller.Delete(row.Id);

		// Assert
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.Syllabuses.AnyAsync(x => x.Id == row.Id));
	}
}
