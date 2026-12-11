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
        /// <summary>Zwraca przedmiot po identyfikatorze.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SubjectResponse>> GetById(int id)
        {
            var subject = await _db.Subjects
                .AsNoTracking()
                .FirstOrDefaultAsync(subject => subject.Id == id);

            if (subject is null)
            {
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono przedmiotu."
                });
            }

            return Ok(new SubjectResponse
            {
                Id = subject.Id,
                Code = subject.Code,
                NamePl = subject.NamePl,
                NameEn = subject.NameEn
            });
        }

        /// <summary>Edytuje istniejący przedmiot.</summary>
        [HttpPut("{id:int}")]
        [SessionAuthorize]
        public async Task<ActionResult<SubjectResponse>> Update(
            int id, CreateSubjectRequest request)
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
                        Message = "Tylko nauczyciel lub administrator może edytować przedmiot."
                    });
            }

            var subject = await _db.Subjects
                .FirstOrDefaultAsync(subject => subject.Id == id);

            if (subject is null)
            {
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono przedmiotu."
                });
            }

            string code = request.Code.Trim();
            string namePl = request.NamePl.Trim();
            string nameEn = request.NameEn.Trim();

            if (string.IsNullOrWhiteSpace(code) ||
                string.IsNullOrWhiteSpace(namePl) ||
                string.IsNullOrWhiteSpace(nameEn))
            {
                return BadRequest(new DefaultException
                {
                    Message = "Kod i nazwy przedmiotu są wymagane."
                });
            }

            bool codeExists = await _db.Subjects
                .AnyAsync(item => item.Code == code && item.Id != id);

            if (codeExists)
            {
                return Conflict(new DefaultException
                {
                    Message = "Przedmiot o podanym kodzie już istnieje."
                });
            }

            subject.Code = code;
            subject.NamePl = namePl;
            subject.NameEn = nameEn;

            await _db.SaveChangesAsync();

            return Ok(new SubjectResponse
            {
                Id = subject.Id,
                Code = subject.Code,
                NamePl = subject.NamePl,
                NameEn = subject.NameEn
            });
        }

        /// <summary>Usuwa przedmiot.</summary>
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
                        Message = "Tylko nauczyciel lub administrator może usunąć przedmiot."
                    });
            }

            var subject = await _db.Subjects
                .FirstOrDefaultAsync(subject => subject.Id == id);

            if (subject is null)
            {
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono przedmiotu."
                });
            }

            _db.Subjects.Remove(subject);

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new DefaultException
                {
                    Message = "Nie można usunąć przedmiotu, ponieważ jest przypisany do sylabusa."
                });
            }

            return NoContent();
        }
    }

        
}
