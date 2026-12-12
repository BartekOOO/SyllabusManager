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

public class UnitTest1 : IDisposable
{
	// xUnit tworzy osobny obiekt i bazę dla każdego testu.
	private readonly SyllabusDbContext db = new(new DbContextOptionsBuilder<SyllabusDbContext>()
		.UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

	public void Dispose() => db.Dispose();

	private T Add<T>(T row) where T : class
	{
		db.Add(row);
		db.SaveChanges();
		return row;
	}

	private User Teacher() => db.Users.FirstOrDefault() ?? Add(new User
	{
		Email = "teacher@example.com",
		FirstName = "Jan",
		LastName = "Kowalski",
		PasswordHash = "test-only",
		Role = UserRole.Teacher
	});

	// Symulacja sesji nauczyciela dla operacji zapisu i usuwania.
	private T AsTeacher<T>(T controller) where T : ControllerBase
	{
		controller.ControllerContext = new() { HttpContext = new DefaultHttpContext() };
		controller.HttpContext.Items[SessionAuthorizationMiddleware.UserIdKey] = Teacher().Id;
		return controller;
	}

	private static T Ok<T>(ActionResult<T> result) =>
		Assert.IsAssignableFrom<T>(Assert.IsType<OkObjectResult>(result.Result).Value);

	// Typ wartości wyliczeniowej wynika z właściwości modelu.
	private static T FirstEnum<T>(Func<T> typeHint) where T : struct, Enum =>
		Enum.GetValues<T>()[0];

	private FieldOfStudy SeedFieldOfStudy() => Add(new FieldOfStudy { Name = "Informatyka" });

	private Subject SeedSubject() => Add(new Subject
	{
		Code = "INF01",
		NamePl = "Programowanie",
		NameEn = "Programming"
	});

	private SyllabusEntity SeedSyllabus() => Add(new SyllabusEntity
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

	private LearningOutcome SeedLearningOutcome() => Add(new LearningOutcome
	{
		SyllabusId = SeedSyllabus().Id,
		Symbol = "W01",
		Description = "Wiedza",
		Category = FirstEnum(() => default(LearningOutcome)!.Category),
		ProgramOutcomeCodes = "K_W01",
		VerificationMethod = "Egzamin"
	});

	private SyllabusClass SeedSyllabusClass() => Add(new SyllabusClass
	{
		SyllabusId = SeedSyllabus().Id,
		Hours = 15,
		Topics = "Wprowadzenie",
		ClassType = FirstEnum(() => default(SyllabusClass)!.ClassType),
		StudyMode = FirstEnum(() => default(SyllabusClass)!.StudyMode)
	});

	private SyllabusWorkload SeedSyllabusWorkload() => Add(new SyllabusWorkload
	{
		SyllabusId = SeedSyllabus().Id,
		Activity = "Praca własna",
		Hours = 15,
		StudyMode = FirstEnum(() => default(SyllabusWorkload)!.StudyMode)
	});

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

	private static RegisterUserRequest Registration() => new()
	{
		Email = "test@example.com",
		Password = "TestoweHaslo123!",
		FirstName = "Jan",
		LastName = "Kowalski"
	};

	// ===== FieldOfStudyController =====

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany kierunek studiów.
	[Fact]
	public async Task FieldOfStudy_GetAll()
	{
		var row = SeedFieldOfStudy();
		var item = Assert.Single(Ok(await new FieldOfStudyController(db).GetAll()));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Informatyka", item.Name);
	}

	// Sprawdza, czy kontroler zwraca właściwe dane kierunku studiów po ID.
	[Fact]
	public async Task FieldOfStudy_GetById()
	{
		var row = SeedFieldOfStudy();
		var item = Ok(await new FieldOfStudyController(db).GetById(row.Id));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Informatyka", item.Name);
	}

	// Sprawdza, czy kontroler zapisuje w bazie kierunek studiów.
	[Fact]
	public async Task FieldOfStudy_Create()
	{
		var api = AsTeacher(new FieldOfStudyController(db));
		var result = await api.Create(new() { Name = "Matematyka" });
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.FieldsOfStudy.AsNoTracking().SingleAsync();
		Assert.Equal("Matematyka", saved.Name);
	}

	// Sprawdza, czy kontroler zapisuje zmianę nazwy kierunku na „Matematyka”.
	[Fact]
	public async Task FieldOfStudy_Update()
	{
		var row = SeedFieldOfStudy();
		var api = AsTeacher(new FieldOfStudyController(db));
		var result = await api.Update(row.Id, new() { Name = "Matematyka" });
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.FieldsOfStudy.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal("Matematyka", saved.Name);
	}

	// Sprawdza, czy kontroler usuwa kierunek studiów z bazy i zwraca 204.
	[Fact]
	public async Task FieldOfStudy_Delete()
	{
		var row = SeedFieldOfStudy();
		var result = await AsTeacher(new FieldOfStudyController(db)).Delete(row.Id);
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.FieldsOfStudy.AnyAsync(x => x.Id == row.Id));
	}

	// ===== SubjectController =====

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany przedmiot.
	[Fact]
	public async Task Subject_GetAll()
	{
		var row = SeedSubject();
		var item = Assert.Single(Ok(await new SubjectController(db).GetAll()));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Programowanie", item.NamePl);
	}

	// Sprawdza, czy kontroler zwraca właściwe dane przedmiotu po ID.
	[Fact]
	public async Task Subject_GetById()
	{
		var row = SeedSubject();
		var item = Ok(await new SubjectController(db).GetById(row.Id));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Programowanie", item.NamePl);
	}

	// Sprawdza, czy kontroler zapisuje w bazie przedmiot.
	[Fact]
	public async Task Subject_Create()
	{
		var api = AsTeacher(new SubjectController(db));
		var result = await api.Create(new() { Code = "INF02", NamePl = "Algorytmy", NameEn = "Programming" });
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Subjects.AsNoTracking().SingleAsync();
		Assert.Equal("Algorytmy", saved.NamePl);
	}

	// Sprawdza, czy kontroler zapisuje zmianę nazwy przedmiotu na „Algorytmy”.
	[Fact]
	public async Task Subject_Update()
	{
		var row = SeedSubject();
		var api = AsTeacher(new SubjectController(db));
		var result = await api.Update(row.Id, new() { Code = "INF01", NamePl = "Algorytmy", NameEn = "Programming" });
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Subjects.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal("Algorytmy", saved.NamePl);
	}

	// Sprawdza, czy kontroler usuwa przedmiot z bazy i zwraca 204.
	[Fact]
	public async Task Subject_Delete()
	{
		var row = SeedSubject();
		var result = await AsTeacher(new SubjectController(db)).Delete(row.Id);
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.Subjects.AnyAsync(x => x.Id == row.Id));
	}

	// ===== SyllabusController =====

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany sylabus.
	[Fact]
	public async Task Syllabus_GetAll()
	{
		var row = SeedSyllabus();
		var item = Assert.Single(Ok(await new SyllabusController(db).GetAll()));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(1m, Convert.ToDecimal(item.Semester));
	}

	// Sprawdza, czy kontroler zwraca właściwe dane sylabusa po ID.
	[Fact]
	public async Task Syllabus_GetById()
	{
		var row = SeedSyllabus();
		var item = Ok(await new SyllabusController(db).GetById(row.Id));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(1m, Convert.ToDecimal(item.Semester));
	}

	// Sprawdza, czy kontroler zapisuje w bazie sylabus.
	[Fact]
	public async Task Syllabus_Create()
	{
		var api = AsTeacher(new SyllabusController(db));
		var result = await api.Create(CreateData(SeedSubject().Id, SeedFieldOfStudy().Id));
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Syllabuses.AsNoTracking().SingleAsync();
		Assert.Equal(1m, Convert.ToDecimal(saved.Semester));
	}

	// Sprawdza, czy kontroler zapisuje zmianę semestru z pierwszego na drugi.
	[Fact]
	public async Task Syllabus_Update()
	{
		var row = SeedSyllabus();
		var api = AsTeacher(new SyllabusController(db));
		var result = await api.Update(row.Id, UpdateData(row.SubjectId, row.FieldOfStudyId));
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.Syllabuses.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal(2m, Convert.ToDecimal(saved.Semester));
	}

	// Sprawdza, czy kontroler usuwa sylabus z bazy i zwraca 204.
	[Fact]
	public async Task Syllabus_Delete()
	{
		var row = SeedSyllabus();
		var result = await AsTeacher(new SyllabusController(db)).Delete(row.Id);
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.Syllabuses.AnyAsync(x => x.Id == row.Id));
	}

	// ===== LearningOutcomeController =====

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany efekt uczenia się.
	[Fact]
	public async Task LearningOutcome_GetAll()
	{
		var row = SeedLearningOutcome();
		var item = Assert.Single(Ok(await new LearningOutcomeController(db).GetAll()));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Wiedza", item.Description);
	}

	// Sprawdza, czy kontroler zwraca właściwe dane efektu uczenia się po ID.
	[Fact]
	public async Task LearningOutcome_GetById()
	{
		var row = SeedLearningOutcome();
		var item = Ok(await new LearningOutcomeController(db).GetById(row.Id));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal("Wiedza", item.Description);
	}

	// Sprawdza, czy kontroler zapisuje w bazie efekt uczenia się.
	[Fact]
	public async Task LearningOutcome_Create()
	{
		var api = AsTeacher(new LearningOutcomeController(db));
		var result = await api.Create(new()
		{
			SyllabusId = SeedSyllabus().Id,
			Symbol = "W01",
			Description = "Wiedza",
			ProgramOutcomeCodes = "K_W01",
			VerificationMethod = "Egzamin",
			Category = FirstEnum(() => default(CreateLearningOutcomeRequest)!.Category)
		});
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.LearningOutcomes.AsNoTracking().SingleAsync();
		Assert.Equal("Wiedza", saved.Description);
	}

	// Sprawdza, czy kontroler zapisuje nowy opis efektu uczenia się.
	[Fact]
	public async Task LearningOutcome_Update()
	{
		var row = SeedLearningOutcome();
		var api = AsTeacher(new LearningOutcomeController(db));
		var result = await api.Update(row.Id, new()
		{
			SyllabusId = row.SyllabusId,
			Symbol = "W01",
			Description = "Nowy opis",
			ProgramOutcomeCodes = "K_W01",
			VerificationMethod = "Egzamin",
			Category = FirstEnum(() => default(UpdateLearningOutcomeRequest)!.Category)
		});
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.LearningOutcomes.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal("Nowy opis", saved.Description);
	}

	// Sprawdza, czy kontroler usuwa efekt uczenia się z bazy i zwraca 204.
	[Fact]
	public async Task LearningOutcome_Delete()
	{
		var row = SeedLearningOutcome();
		var result = await AsTeacher(new LearningOutcomeController(db)).Delete(row.Id);
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.LearningOutcomes.AnyAsync(x => x.Id == row.Id));
	}

	// ===== SyllabusClassController =====

	// Sprawdza, czy lista zawiera dokładnie jeden zapisany wpis dotyczący zajęć.
	[Fact]
	public async Task SyllabusClass_GetAll()
	{
		var row = SeedSyllabusClass();
		var item = Assert.Single(Ok(await new SyllabusClassController(db).GetAll()));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zwraca właściwe dane wpisu dotyczącego zajęć po ID.
	[Fact]
	public async Task SyllabusClass_GetById()
	{
		var row = SeedSyllabusClass();
		var item = Ok(await new SyllabusClassController(db).GetById(row.Id));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zapisuje w bazie wpis dotyczący zajęć.
	[Fact]
	public async Task SyllabusClass_Create()
	{
		var api = AsTeacher(new SyllabusClassController(db));
		var result = await api.Create(new()
		{
			SyllabusId = SeedSyllabus().Id,
			Hours = 15,
			Topics = "Wprowadzenie",
			ClassType = FirstEnum(() => default(CreateSyllabusClassRequest)!.ClassType),
			StudyMode = FirstEnum(() => default(CreateSyllabusClassRequest)!.StudyMode)
		});
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.SyllabusClasses.AsNoTracking().SingleAsync();
		Assert.Equal(15m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler zapisuje zmianę liczby godzin zajęć z 15 na 30.
	[Fact]
	public async Task SyllabusClass_Update()
	{
		var row = SeedSyllabusClass();
		var api = AsTeacher(new SyllabusClassController(db));
		var result = await api.Update(row.Id, new()
		{
			SyllabusId = row.SyllabusId,
			Hours = 30,
			Topics = "Wprowadzenie",
			ClassType = FirstEnum(() => default(UpdateSyllabusClassRequest)!.ClassType),
			StudyMode = FirstEnum(() => default(UpdateSyllabusClassRequest)!.StudyMode)
		});
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.SyllabusClasses.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal(30m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler usuwa wpis dotyczący zajęć z bazy i zwraca 204.
	[Fact]
	public async Task SyllabusClass_Delete()
	{
		var row = SeedSyllabusClass();
		var result = await AsTeacher(new SyllabusClassController(db)).Delete(row.Id);
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.SyllabusClasses.AnyAsync(x => x.Id == row.Id));
	}

	// ===== SyllabusWorkloadController =====

	// Sprawdza, czy lista zawiera dokładnie jedną zapisaną pozycję nakładu pracy.
	[Fact]
	public async Task SyllabusWorkload_GetAll()
	{
		var row = SeedSyllabusWorkload();
		var item = Assert.Single(Ok(await new SyllabusWorkloadController(db).GetAll()));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zwraca właściwe dane pozycji nakładu pracy po ID.
	[Fact]
	public async Task SyllabusWorkload_GetById()
	{
		var row = SeedSyllabusWorkload();
		var item = Ok(await new SyllabusWorkloadController(db).GetById(row.Id));
		Assert.Equal(row.Id, item.Id);
		Assert.Equal(15m, Convert.ToDecimal(item.Hours));
	}

	// Sprawdza, czy kontroler zapisuje w bazie pozycję nakładu pracy.
	[Fact]
	public async Task SyllabusWorkload_Create()
	{
		var api = AsTeacher(new SyllabusWorkloadController(db));
		var result = await api.Create(new()
		{
			SyllabusId = SeedSyllabus().Id,
			Hours = 15,
			Activity = "Praca własna",
			StudyMode = FirstEnum(() => default(CreateSyllabusWorkloadRequest)!.StudyMode)
		});
		Assert.IsType<CreatedAtActionResult>(result.Result);
		var saved = await db.SyllabusWorkloads.AsNoTracking().SingleAsync();
		Assert.Equal(15m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler zapisuje zmianę nakładu pracy z 15 na 30 godzin.
	[Fact]
	public async Task SyllabusWorkload_Update()
	{
		var row = SeedSyllabusWorkload();
		var api = AsTeacher(new SyllabusWorkloadController(db));
		var result = await api.Update(row.Id, new()
		{
			SyllabusId = row.SyllabusId,
			Hours = 30,
			Activity = "Praca własna",
			StudyMode = FirstEnum(() => default(UpdateSyllabusWorkloadRequest)!.StudyMode)
		});
		Assert.IsType<OkObjectResult>(result.Result);
		var saved = await db.SyllabusWorkloads.AsNoTracking().SingleAsync(x => x.Id == row.Id);
		Assert.Equal(30m, Convert.ToDecimal(saved.Hours));
	}

	// Sprawdza, czy kontroler usuwa pozycję nakładu pracy z bazy i zwraca 204.
	[Fact]
	public async Task SyllabusWorkload_Delete()
	{
		var row = SeedSyllabusWorkload();
		var result = await AsTeacher(new SyllabusWorkloadController(db)).Delete(row.Id);
		Assert.IsType<NoContentResult>(result);
		Assert.False(await db.SyllabusWorkloads.AnyAsync(x => x.Id == row.Id));
	}

	// ===== UserController =====

	// Sprawdza, czy rejestracja zapisuje użytkownika z rolą nauczyciela i zahaszowanym hasłem.
	[Fact]
	public async Task User_Register()
	{
		var controller = new UserController(db);
		var request = Registration();
		var result = await controller.Register(request);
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
		var controller = new UserController(db);
		var request = Registration();
		await controller.Register(request);
		var result = await controller.Login(new() { Email = request.Email, Password = request.Password });
		var ok = Assert.IsType<OkObjectResult>(result);
		var session = Assert.IsType<string>(ok.Value);
		Assert.True(Guid.TryParse(session, out _));
	}
}
