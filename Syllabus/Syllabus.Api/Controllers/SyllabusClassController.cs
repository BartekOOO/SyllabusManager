
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
	/// <summary>Udostępnia operacje dotyczące rodzajów zajęć w sylabusie.</summary>
	[ApiController]
	[Route("api/syllabus-classes")]
	public sealed class SyllabusClassController : ControllerBase
	{
		private readonly SyllabusDbContext _db;

		public SyllabusClassController(SyllabusDbContext db)
		{
			_db = db;
		}

		/// <summary>Zwraca wszystkie pozycje zajęć.</summary>
		[SessionAuthorize]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<SyllabusClassResponse>>> GetAll()
		{
			var visible = _db.VisibleSyllabuses(HttpContext);
			List<SyllabusClassResponse> classes = await _db.SyllabusClasses
				.AsNoTracking()
				.Where(row => visible.Any(s => s.Id == row.SyllabusId))
				.OrderBy(item => item.SyllabusId)
				.ThenBy(item => item.ClassType)
				.ThenBy(item => item.StudyMode)
				.Select(item => new SyllabusClassResponse
				{
					Id = item.Id,
					SyllabusId = item.SyllabusId,
					ClassType = item.ClassType,
					StudyMode = item.StudyMode,
					Hours = item.Hours,
					Topics = item.Topics
				})
				.ToListAsync();

			return Ok(classes);
		}

		/// <summary>Zwraca pozycję zajęć po ID.</summary>
		[SessionAuthorize]
		[HttpGet("{id:int}")]
		public async Task<ActionResult<SyllabusClassResponse>> GetById(int id)
		{
			var visible = _db.VisibleSyllabuses(HttpContext);
			var item = await _db.SyllabusClasses
				.AsNoTracking()
				.Where(row => visible.Any(s => s.Id == row.SyllabusId))
				.Where(item => item.Id == id)
				.Select(item => new SyllabusClassResponse
				{
					Id = item.Id,
					SyllabusId = item.SyllabusId,
					ClassType = item.ClassType,
					StudyMode = item.StudyMode,
					Hours = item.Hours,
					Topics = item.Topics
				})
				.FirstOrDefaultAsync();

			if (item is null)
				return NotFound(new DefaultException
				{
					Message = "Nie znaleziono pozycji zajęć."
				});

			return Ok(item);
		}

		/// <summary>Dodaje nową pozycję zajęć.</summary>
		[HttpPost]
		[SessionAuthorize]
		public async Task<ActionResult<SyllabusClassResponse>> Create(
			CreateSyllabusClassRequest request)
		{
			int userId = (int)HttpContext.Items[
				SessionAuthorizationMiddleware.UserIdKey]!;

			User? user = await _db.Users
				.AsNoTracking()
				.FirstOrDefaultAsync(user => user.Id == userId);

			if (user is null)
				return Unauthorized(new DefaultException
				{
					Message = "Użytkownik nie istnieje."
				});

			if (user.Role != UserRole.Teacher &&
				user.Role != UserRole.Administrator)
				return StatusCode(StatusCodes.Status403Forbidden,
					new DefaultException
					{
						Message = "Tylko nauczyciel lub administrator może dodać zajęcia."
					});

			if (request.Hours <= 0 ||
				!Enum.IsDefined(request.ClassType) ||
				!Enum.IsDefined(request.StudyMode))
				return BadRequest(new DefaultException
				{
					Message = "Podano nieprawidłowe dane zajęć."
				});

			var status = await _db.Syllabuses.Where(s => s.Id == request.SyllabusId)
				.Select(s => (SyllabusStatus?)s.Status).SingleOrDefaultAsync();

			if (status == SyllabusStatus.Archived)
				return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

			if (status is null)
				return BadRequest(new DefaultException
				{
					Message = "Podany sylabus nie istnieje."
				});

			bool classExists = await _db.SyllabusClasses.AnyAsync(
				item =>
					item.SyllabusId == request.SyllabusId &&
					item.ClassType == request.ClassType &&
					item.StudyMode == request.StudyMode);

			if (classExists)
				return Conflict(new DefaultException
				{
					Message = "Taka pozycja zajęć już istnieje dla tego sylabusa i formy studiów."
				});

			var syllabusClass = new SyllabusClass
			{
				SyllabusId = request.SyllabusId,
				ClassType = request.ClassType,
				StudyMode = request.StudyMode,
				Hours = request.Hours,
				Topics = request.Topics?.Trim()
			};

			_db.SyllabusClasses.Add(syllabusClass);
			await _db.SaveChangesAsync();

			var response = new SyllabusClassResponse
			{
				Id = syllabusClass.Id,
				SyllabusId = syllabusClass.SyllabusId,
				ClassType = syllabusClass.ClassType,
				StudyMode = syllabusClass.StudyMode,
				Hours = syllabusClass.Hours,
				Topics = syllabusClass.Topics
			};

			return CreatedAtAction(
				nameof(GetById),
				new { id = syllabusClass.Id },
				response);
		}

		/// <summary>Edytuje istniejącą pozycję zajęć.</summary>
		[HttpPut("{id:int}")]
		[SessionAuthorize]
		public async Task<ActionResult<SyllabusClassResponse>> Update(
			int id,
			UpdateSyllabusClassRequest request)
		{
			int userId = (int)HttpContext.Items[
				SessionAuthorizationMiddleware.UserIdKey]!;

			User? user = await _db.Users
				.AsNoTracking()
				.FirstOrDefaultAsync(user => user.Id == userId);

			if (user is null)
				return Unauthorized(new DefaultException
				{
					Message = "Użytkownik nie istnieje."
				});

			if (user.Role != UserRole.Teacher &&
				user.Role != UserRole.Administrator)
				return StatusCode(StatusCodes.Status403Forbidden,
					new DefaultException
					{
						Message = "Tylko nauczyciel lub administrator może edytować zajęcia."
					});

			var syllabusClass = await _db.SyllabusClasses
				.FirstOrDefaultAsync(item => item.Id == id);

			if (syllabusClass is null)
				return NotFound(new DefaultException
				{
					Message = "Nie znaleziono pozycji zajęć."
				});

			if (request.Hours <= 0 ||
				!Enum.IsDefined(request.ClassType) ||
				!Enum.IsDefined(request.StudyMode))
				return BadRequest(new DefaultException
				{
					Message = "Podano nieprawidłowe dane zajęć."
				});

			var status = await _db.Syllabuses.Where(s => s.Id == request.SyllabusId)
				.Select(s => (SyllabusStatus?)s.Status).SingleOrDefaultAsync();

			if (status == SyllabusStatus.Archived ||
				(syllabusClass.SyllabusId != request.SyllabusId && await _db.Syllabuses.AnyAsync(
				    s => s.Id == syllabusClass.SyllabusId && s.Status == SyllabusStatus.Archived)))
				return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

			if (status is null)
				return BadRequest(new DefaultException
				{
					Message = "Podany sylabus nie istnieje."
				});

			bool duplicateExists = await _db.SyllabusClasses.AnyAsync(
				item =>
					item.Id != id &&
					item.SyllabusId == request.SyllabusId &&
					item.ClassType == request.ClassType &&
					item.StudyMode == request.StudyMode);

			if (duplicateExists)
				return Conflict(new DefaultException
				{
					Message = "Taka pozycja zajęć już istnieje dla tego sylabusa i formy studiów."
				});

			syllabusClass.SyllabusId = request.SyllabusId;
			syllabusClass.ClassType = request.ClassType;
			syllabusClass.StudyMode = request.StudyMode;
			syllabusClass.Hours = request.Hours;
			syllabusClass.Topics = request.Topics?.Trim();

			await _db.SaveChangesAsync();

			return Ok(new SyllabusClassResponse
			{
				Id = syllabusClass.Id,
				SyllabusId = syllabusClass.SyllabusId,
				ClassType = syllabusClass.ClassType,
				StudyMode = syllabusClass.StudyMode,
				Hours = syllabusClass.Hours,
				Topics = syllabusClass.Topics
			});
		}

		/// <summary>Usuwa pozycję zajęć.</summary>
		[HttpDelete("{id:int}")]
		[SessionAuthorize]
		public async Task<IActionResult> Delete(int id)
		{
			int userId = (int)HttpContext.Items[
				SessionAuthorizationMiddleware.UserIdKey]!;

			User? user = await _db.Users
				.AsNoTracking()
				.FirstOrDefaultAsync(user => user.Id == userId);

			if (user is null)
				return Unauthorized(new DefaultException
				{
					Message = "Użytkownik nie istnieje."
				});

			if (user.Role != UserRole.Teacher &&
				user.Role != UserRole.Administrator)
				return StatusCode(StatusCodes.Status403Forbidden,
					new DefaultException
					{
						Message = "Tylko nauczyciel lub administrator może usunąć zajęcia."
					});

			var syllabusClass = await _db.SyllabusClasses
				.FirstOrDefaultAsync(item => item.Id == id);

			if (syllabusClass is null)
				return NotFound(new DefaultException
				{
					Message = "Nie znaleziono pozycji zajęć."
				});

			if (await _db.Syllabuses.AnyAsync(s => s.Id == syllabusClass.SyllabusId && s.Status == SyllabusStatus.Archived))
				return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

			_db.SyllabusClasses.Remove(syllabusClass);
			await _db.SaveChangesAsync();

			return NoContent();
		}
	}
}
