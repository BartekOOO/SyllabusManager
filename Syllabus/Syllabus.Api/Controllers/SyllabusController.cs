using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostêpnia operacje dotycz¹ce sylabusów.</summary>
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
        [HttpGet("get-syllabuses")]
        public async Task<ActionResult<IEnumerable<CreateSyllabusResponse>>> GetAll()
        {
            var syllabuses = await _db.Syllabuses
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
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CreateSyllabusResponse>> GetById(int id)
        {
            var syllabus = await _db.Syllabuses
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
                    Message = "U¿ytkownik nie istnieje."
                });
            }

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e utworzyæ sylabus."
                    });
            }

            if (!Enum.IsDefined(request.DegreeLevel) ||
                !Enum.IsDefined(request.StudyProfile))
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nieprawid³owy poziom lub profil studiów."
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
                    Message = "Sylabus dla podanych danych ju¿ istnieje."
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

        /// <summary>Aktualizuje istniej¹cy sylabus.</summary>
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
                    Message = "U¿ytkownik nie istnieje."
                });
            }

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e edytowaæ sylabus."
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

            if (!Enum.IsDefined(request.DegreeLevel) ||
                !Enum.IsDefined(request.StudyProfile))
            {
                return BadRequest(new DefaultException
                {
                    Message = "Nieprawid³owy poziom lub profil studiów."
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
                    Message = "Sylabus dla podanych danych ju¿ istnieje."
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
                    Message = "U¿ytkownik nie istnieje."
                });
            }

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e usun¹æ sylabus."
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

            _db.Syllabuses.Remove(syllabus);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new DefaultException
                {
                    Message = "Nie mo¿na usun¹æ sylabusa, poniewa¿ posiada powi¹zane dane."
                });
            }

            return NoContent();
        }

        /// <summary>Mapuje model sylabusa na odpowiedŸ API.</summary>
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