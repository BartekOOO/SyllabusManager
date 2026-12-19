using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostępnia operacje dotyczące sylabusów.</summary>
    [ApiController]
    [Route("api/syllabuses")]
    public sealed class SyllabusController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public SyllabusController(SyllabusDbContext db)
        {
            _db = db;
        }

        /// <summary>Pobiera wszystkie sylabusy.</summary>
        [SessionAuthorize]
        [HttpGet("get-syllabuses")]
        public async Task<ActionResult<IEnumerable<CreateSyllabusResponse>>> GetAll()
        {
            var syllabuses = await _db.VisibleSyllabuses(HttpContext)
                .AsNoTracking()
                .OrderBy(syllabus => syllabus.Id)
                .Select(syllabus => new CreateSyllabusResponse
                {
                    Id = syllabus.Id,
                    SubjectId = syllabus.SubjectId,
                    FieldOfStudyId = syllabus.FieldOfStudyId,
                    OrganizationalUnit = syllabus.OrganizationalUnit,
                    TeachingLanguage = syllabus.TeachingLanguage,
                    DegreeLevel = syllabus.DegreeLevel.ToString(),
                    StudyProfile = syllabus.StudyProfile.ToString(),
                    AcademicYear = syllabus.AcademicYear,
                    Semester = syllabus.Semester,
                    EctsCredits = syllabus.EctsCredits,
                    IsElective = syllabus.IsElective,
                    Status = syllabus.Status.ToString()
                })
                .ToListAsync();

            return Ok(syllabuses);
        }

        /// <summary>Pobiera sylabus po identyfikatorze.</summary>
        [SessionAuthorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CreateSyllabusResponse>> GetById(int id)
        {
            var syllabus = await _db.VisibleSyllabuses(HttpContext)
                .AsNoTracking()
                .FirstOrDefaultAsync(syllabus => syllabus.Id == id);

            if (syllabus is null)
            {
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono sylabusa."
                });
            }

            return Ok(MapResponse(syllabus));
        }

        /// <summary>Tworzy nowy sylabus.</summary>
        [HttpPost("create-syllabus")]
        [SessionAuthorize]
        public async Task<ActionResult<CreateSyllabusResponse>> Create(
            CreateSyllabusRequest request)
        {
            int userId = (int)HttpContext.Items[
                SessionAuthorizationMiddleware.UserIdKey]!;

            User? user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == userId);

            if (user is null)
            {
                return Unauthorized(new DefaultException
                {
                    Message = "Użytkownik nie istnieje."
                });
            }

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator może utworzyć sylabus."
                    });
            }

            if (!Enum.IsDefined(request.DegreeLevel) ||
                !Enum.IsDefined(request.StudyProfile))
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nieprawidłowy poziom lub profil studiów."
                });
            }

            bool subjectExists = await _db.Subjects
                .AnyAsync(subject => subject.Id == request.SubjectId);

            if (!subjectExists)
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nie znaleziono wskazanego przedmiotu."
                });
            }

            bool fieldOfStudyExists = await _db.FieldsOfStudy
                .AnyAsync(field => field.Id == request.FieldOfStudyId);

            if (!fieldOfStudyExists)
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nie znaleziono wskazanego kierunku studiów."
                });
            }

            bool duplicateExists = await _db.Syllabuses.AnyAsync(syllabus =>
                syllabus.SubjectId == request.SubjectId &&
                syllabus.FieldOfStudyId == request.FieldOfStudyId &&
                syllabus.DegreeLevel == request.DegreeLevel &&
                syllabus.StudyProfile == request.StudyProfile &&
                syllabus.AcademicYear == request.AcademicYear &&
                syllabus.Semester == request.Semester);

            if (duplicateExists)
            {
                return Conflict(new DefaultException
                {
                    Message = "Sylabus dla podanych danych już istnieje."
                });
            }

            var syllabus = new Models.Syllabus
            {
                SubjectId = request.SubjectId,
                FieldOfStudyId = request.FieldOfStudyId,
                OrganizationalUnit = request.OrganizationalUnit.Trim(),
                TeachingLanguage = request.TeachingLanguage.Trim(),
                DegreeLevel = request.DegreeLevel,
                StudyProfile = request.StudyProfile,
                AcademicYear = request.AcademicYear.Trim(),
                Semester = request.Semester,
                EctsCredits = request.EctsCredits,
                IsElective = request.IsElective,
                InstructorsDescription = request.InstructorsDescription,
                Objectives = request.Objectives,
                Prerequisites = request.Prerequisites,
                TeachingMethods = request.TeachingMethods,
                AssessmentRules = request.AssessmentRules,
                BasicLiterature = request.BasicLiterature,
                AdditionalLiterature = request.AdditionalLiterature,
                Remarks = request.Remarks,
                Status = SyllabusStatus.Draft,
                CreatedByUserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Syllabuses.Add(syllabus);
            await _db.SaveChangesAsync();

            return Ok(MapResponse(syllabus));
        }

        /// <summary>Aktualizuje istniejący sylabus.</summary>
        [HttpPut("{id:int}")]
        [SessionAuthorize]
        public async Task<ActionResult<CreateSyllabusResponse>> Update(
            int id,
            UpdateSyllabusRequest request)
        {
            int userId = (int)HttpContext.Items[
                SessionAuthorizationMiddleware.UserIdKey]!;

            User? user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Id == userId);

            if (user is null)
            {
                return Unauthorized(new DefaultException
                {
                    Message = "Użytkownik nie istnieje."
                });
            }

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator może edytować sylabus."
                    });
            }

            var syllabus = await _db.Syllabuses
                .FirstOrDefaultAsync(syllabus => syllabus.Id == id);

            if (syllabus?.Status == SyllabusStatus.Archived)
                return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

            if (syllabus is null)
            {
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono sylabusa."
                });
            }

            if (!Enum.IsDefined(request.DegreeLevel) ||
                !Enum.IsDefined(request.StudyProfile))
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nieprawidłowy poziom lub profil studiów."
                });
            }

            bool subjectExists = await _db.Subjects
                .AnyAsync(subject => subject.Id == request.SubjectId);

            if (!subjectExists)
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nie znaleziono wskazanego przedmiotu."
                });
            }

            bool fieldOfStudyExists = await _db.FieldsOfStudy
                .AnyAsync(field => field.Id == request.FieldOfStudyId);

            if (!fieldOfStudyExists)
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nie znaleziono wskazanego kierunku studiów."
                });
            }

            bool duplicateExists = await _db.Syllabuses.AnyAsync(item =>
                item.Id != id &&
                item.SubjectId == request.SubjectId &&
                item.FieldOfStudyId == request.FieldOfStudyId &&
                item.DegreeLevel == request.DegreeLevel &&
                item.StudyProfile == request.StudyProfile &&
                item.AcademicYear == request.AcademicYear &&
                item.Semester == request.Semester);

            if (duplicateExists)
            {
                return Conflict(new DefaultException
                {
                    Message = "Sylabus dla podanych danych już istnieje."
                });
            }

            syllabus.SubjectId = request.SubjectId;
            syllabus.FieldOfStudyId = request.FieldOfStudyId;
            syllabus.OrganizationalUnit = request.OrganizationalUnit.Trim();
            syllabus.TeachingLanguage = request.TeachingLanguage.Trim();
            syllabus.DegreeLevel = request.DegreeLevel;
            syllabus.StudyProfile = request.StudyProfile;
            syllabus.AcademicYear = request.AcademicYear.Trim();
            syllabus.Semester = request.Semester;
            syllabus.EctsCredits = request.EctsCredits;
            syllabus.IsElective = request.IsElective;
            syllabus.InstructorsDescription = request.InstructorsDescription;
            syllabus.Objectives = request.Objectives;
            syllabus.Prerequisites = request.Prerequisites;
            syllabus.TeachingMethods = request.TeachingMethods;
            syllabus.AssessmentRules = request.AssessmentRules;
            syllabus.BasicLiterature = request.BasicLiterature;
            syllabus.AdditionalLiterature = request.AdditionalLiterature;
            syllabus.Remarks = request.Remarks;
            syllabus.UpdatedByUserId = userId;
            syllabus.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return Ok(MapResponse(syllabus));
        }

        /// <summary>Usuwa sylabus.</summary>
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
            {
                return Unauthorized(new DefaultException
                {
                    Message = "Użytkownik nie istnieje."
                });
            }

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator może usunąć sylabus."
                    });
            }

            var syllabus = await _db.Syllabuses
                .FirstOrDefaultAsync(syllabus => syllabus.Id == id);

            if (syllabus is null)
            {
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono sylabusa."
                });
            }

            if (syllabus.Status != SyllabusStatus.Draft)
                return Conflict(new DefaultException { Message = "Usunąć można tylko wersję roboczą sylabusa." });

            _db.Syllabuses.Remove(syllabus);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new DefaultException
                {
                    Message = "Nie można usunąć sylabusa, ponieważ posiada powiązane dane."
                });
            }

            return NoContent();
        }

        [HttpPost("{id:int}/publish")]
        [SessionAuthorize]
        public Task<ActionResult<CreateSyllabusResponse>> Publish(int id) =>
            ChangeStatusAsync(id, SyllabusStatus.Draft, SyllabusStatus.Published);

        [HttpPost("{id:int}/archive")]
        [SessionAuthorize]
        public Task<ActionResult<CreateSyllabusResponse>> Archive(int id) =>
            ChangeStatusAsync(id, SyllabusStatus.Published, SyllabusStatus.Archived);

        private async Task<ActionResult<CreateSyllabusResponse>> ChangeStatusAsync(
            int id, SyllabusStatus expected, SyllabusStatus target)
        {
            int userId = (int)HttpContext.Items[SessionAuthorizationMiddleware.UserIdKey]!;
            var user = await _db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Id == userId);
            if (user is null)
                return Unauthorized();
            if (user.Role is not (UserRole.Teacher or UserRole.Administrator))
                return StatusCode(StatusCodes.Status403Forbidden, new DefaultException
                {
                    Message = "Tylko nauczyciel lub administrator może zmienić status sylabusa."
                });

            var syllabus = await _db.Syllabuses.SingleOrDefaultAsync(s => s.Id == id);
            if (syllabus is null)
                return NotFound(new DefaultException { Message = "Nie znaleziono sylabusa." });
            if (syllabus.Status != expected)
                return Conflict(new DefaultException
                {
                    Message = expected == SyllabusStatus.Draft
                        ? "Opublikować można tylko wersję roboczą sylabusa."
                        : "Zarchiwizować można tylko opublikowany sylabus."
                });

            if (target == SyllabusStatus.Published &&
                (syllabus.SubjectId <= 0 || syllabus.FieldOfStudyId <= 0 ||
                 string.IsNullOrWhiteSpace(syllabus.OrganizationalUnit) ||
                 string.IsNullOrWhiteSpace(syllabus.TeachingLanguage) ||
                 string.IsNullOrWhiteSpace(syllabus.AcademicYear) ||
                 syllabus.Semester < 1 || syllabus.EctsCredits < 0 ||
                 !Enum.IsDefined(syllabus.DegreeLevel) || !Enum.IsDefined(syllabus.StudyProfile)))
                return BadRequest(new DefaultException { Message = "Przed publikacją uzupełnij dane podstawowe sylabusa." });

            syllabus.Status = target;
            syllabus.UpdatedByUserId = userId;
            syllabus.UpdatedAt = DateTime.UtcNow;
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new DefaultException { Message = "Status sylabusa zmienił się. Odśwież stronę." });
            }

            return Ok(MapResponse(syllabus));
        }

        /// <summary>Mapuje model sylabusa na odpowiedź API.</summary>
        private static CreateSyllabusResponse MapResponse(
            Models.Syllabus syllabus)
        {
            return new CreateSyllabusResponse
            {
                Id = syllabus.Id,
                SubjectId = syllabus.SubjectId,
                FieldOfStudyId = syllabus.FieldOfStudyId,
                OrganizationalUnit = syllabus.OrganizationalUnit,
                TeachingLanguage = syllabus.TeachingLanguage,
                DegreeLevel = syllabus.DegreeLevel.ToString(),
                StudyProfile = syllabus.StudyProfile.ToString(),
                AcademicYear = syllabus.AcademicYear,
                Semester = syllabus.Semester,
                EctsCredits = syllabus.EctsCredits,
                IsElective = syllabus.IsElective,
                Status = syllabus.Status.ToString()
            };
        }
    }
}
