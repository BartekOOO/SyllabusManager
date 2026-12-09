using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostępnia operacje dotyczące przedmiotów akademickich.</summary>
    [ApiController]
    [Route("api/subjects")]
    public sealed class SubjectController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        /// <summary>Tworzy kontroler przedmiotów.</summary>
        /// <param name="db">Kontekst bazy danych.</param>
        public SubjectController(SyllabusDbContext db)
        {
            _db = db;
        }

        /// <summary>Zwraca wszystkie przedmioty.</summary>
        [HttpGet("get-subjects")]
        public async Task<ActionResult<IEnumerable<SubjectResponse>>> GetAll()
        {
            List<SubjectResponse> subjects = await _db.Subjects
                .AsNoTracking()
                .OrderBy(subject => subject.Code)
                .Select(subject => new SubjectResponse
                {
                    Id = subject.Id,
                    Code = subject.Code,
                    NamePl = subject.NamePl,
                    NameEn = subject.NameEn
                })
                .ToListAsync();

            return Ok(subjects);
        }

        /// <summary>Dodaje nowy przedmiot.</summary>
        [HttpPost("create-subject")]
        [SessionAuthorize]
        public async Task<ActionResult<SubjectResponse>> Create(
            CreateSubjectRequest request)
        {
            int userId = (int)HttpContext.Items[SessionAuthorizationMiddleware.UserIdKey]!;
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

            if (user.Role != UserRole.Teacher && user.Role != UserRole.Administrator)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new DefaultException
                {
                    Message = "Tylko nauczyciel lub administrator może dodać przedmiot."
                });
            }

            string code = request.Code.Trim();

            if (string.IsNullOrWhiteSpace(code) ||
                string.IsNullOrWhiteSpace(request.NamePl) ||
                string.IsNullOrWhiteSpace(request.NameEn))
            {
                return BadRequest(new DefaultException
                {
                    Message = "Kod i nazwy przedmiotu są wymagane."
                });
            }

            bool codeExists = await _db.Subjects
                .AnyAsync(subject => subject.Code == code);

            if (codeExists)
            {
                return Conflict(new DefaultException
                {
                    Message = "Przedmiot o podanym kodzie już istnieje."
                });
            }

            var subject = new Subject
            {
                Code = code,
                NamePl = request.NamePl.Trim(),
                NameEn = request.NameEn.Trim()
            };

            _db.Subjects.Add(subject);
            await _db.SaveChangesAsync();

            var response = new SubjectResponse
            {
                Id = subject.Id,
                Code = subject.Code,
                NamePl = subject.NamePl,
                NameEn = subject.NameEn
            };

            return Ok(response);
        }
    }
}
