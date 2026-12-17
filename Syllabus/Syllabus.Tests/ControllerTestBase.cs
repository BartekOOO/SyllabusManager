using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api;
using Syllabus.Api.Controllers;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;
using Xunit;
using SyllabusEntity = Syllabus.Api.Models.Syllabus;

namespace Syllabus.Tests;

public abstract class ControllerTestBase : IDisposable
{
	protected readonly SyllabusDbContext db = new(new DbContextOptionsBuilder<SyllabusDbContext>()
		.UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

	public void Dispose() => db.Dispose();

	private T Add<T>(T row) where T : class
	{
		db.Add(row);
		db.SaveChanges();
		return row;
	}
	private User Teacher() => db.Users.FirstOrDefault(u => u.Role == UserRole.Teacher) ?? Add(new User
	{
		Email = "teacher@example.com",
		FirstName = "Jan",
		LastName = "Kowalski",
		PasswordHash = "test-only",
		Role = UserRole.Teacher
	});
	protected T AsTeacher<T>(T controller) where T : ControllerBase
	{
		controller.ControllerContext = new() { HttpContext = new DefaultHttpContext() };
		controller.HttpContext.Items[SessionAuthorizationMiddleware.UserIdKey] = Teacher().Id;
		return controller;
	}

	protected static T Ok<T>(ActionResult<T> result) =>
		Assert.IsAssignableFrom<T>(Assert.IsType<OkObjectResult>(result.Result).Value);

	protected static T FirstEnum<T>(Func<T> typeHint) where T : struct, Enum =>
		Enum.GetValues<T>()[0];

	protected FieldOfStudy SeedFieldOfStudy() => Add(new FieldOfStudy { Name = "Informatyka" });

	protected Subject SeedSubject() => Add(new Subject
	{
		Code = "INF01",
		NamePl = "Programowanie",
		NameEn = "Programming"
	});

	protected SyllabusEntity SeedSyllabus() => Add(new SyllabusEntity
	{
		SubjectId = SeedSubject().Id,
		FieldOfStudyId = SeedFieldOfStudy().Id,
		OrganizationalUnit = "Instytut Informatyki",
		TeachingLanguage = "polski",
		DegreeLevel = FirstEnum(() => default(SyllabusEntity)!.DegreeLevel),
		StudyProfile = FirstEnum(() => default(SyllabusEntity)!.StudyProfile),
		AcademicYear = "2026/2027",
		Semester = 1,
		EctsCredits = 5,
		IsElective = false,
		InstructorsDescription = "Nauczyciel",
		Objectives = "Nauka programowania",
		Prerequisites = "Brak",
		TeachingMethods = "Wykład",
		AssessmentRules = "Zaliczenie",
		BasicLiterature = "Podręcznik",
		AdditionalLiterature = "Brak",
		Remarks = "Brak",
		Status = SyllabusStatus.Draft,
		CreatedByUserId = Teacher().Id,
		CreatedAt = DateTime.UtcNow
	});

	protected LearningOutcome SeedLearningOutcome() => Add(new LearningOutcome
	{
		SyllabusId = SeedSyllabus().Id,
		Symbol = "W01",
		Description = "Wiedza",
		Category = FirstEnum(() => default(LearningOutcome)!.Category),
		ProgramOutcomeCodes = "K_W01",
		VerificationMethod = "Egzamin"
	});

	protected SyllabusClass SeedSyllabusClass() => Add(new SyllabusClass
	{
		SyllabusId = SeedSyllabus().Id,
		Hours = 15,
		Topics = "Wprowadzenie",
		ClassType = FirstEnum(() => default(SyllabusClass)!.ClassType),
		StudyMode = FirstEnum(() => default(SyllabusClass)!.StudyMode)
	});

	protected SyllabusWorkload SeedSyllabusWorkload() => Add(new SyllabusWorkload
	{
		SyllabusId = SeedSyllabus().Id,
		Activity = "Praca własna",
		Hours = 15,
		StudyMode = FirstEnum(() => default(SyllabusWorkload)!.StudyMode)
	});
}
