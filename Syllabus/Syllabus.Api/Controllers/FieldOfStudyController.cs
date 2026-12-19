
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    [ApiController]
    [Route("api/fields-of-study")]
    public sealed class FieldOfStudyController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public FieldOfStudyController(SyllabusDbContext db)
        {
            _db = db;
        }

        // Pobieranie wszystkich kierunków
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FieldOfStudyResponse>>> GetAll()
        {
            var fields = await _db.FieldsOfStudy
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new FieldOfStudyResponse
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync();

            return Ok(fields);
        }

        // Pobieranie jednego kierunku
        [HttpGet("{id}")]
        public async Task<ActionResult<FieldOfStudyResponse>> GetById(int id)
        {
            var field = await _db.FieldsOfStudy
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new FieldOfStudyResponse
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .FirstOrDefaultAsync();

            if (field is null)
                return NotFound();

            return Ok(field);
        }

        // Dodawanie kierunku
        [HttpPost]
        [SessionAuthorize]
        public async Task<ActionResult<FieldOfStudyResponse>> Create(
            CreateFieldOfStudyRequest request)
        {
            int userId = (int)HttpContext.Items[
                SessionAuthorizationMiddleware.UserIdKey]!;

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user is null)
                return Unauthorized();

            if (user.Role != Enums.UserRole.Teacher &&
                user.Role != Enums.UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden, new DefaultException
                {
                    Message = "Kierunkami studiów może zarządzać tylko nauczyciel lub administrator."
                });

            string name = request.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Nazwa kierunku jest wymagana.");

            bool exists = await _db.FieldsOfStudy
                .AnyAsync(x => x.Name == name);

            if (exists)
                return Conflict("Kierunek o podanej nazwie już istnieje.");

            var field = new FieldOfStudy
            {
                Name = name
            };

            _db.FieldsOfStudy.Add(field);
            await _db.SaveChangesAsync();

            var response = new FieldOfStudyResponse
            {
                Id = field.Id,
                Name = field.Name
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = field.Id },
                response);
        }

        // Edycja kierunku
        [HttpPut("{id}")]
        [SessionAuthorize]
        public async Task<ActionResult<FieldOfStudyResponse>> Update(
            int id,
            UpdateFieldOfStudyRequest request)
        {
            int userId = (int)HttpContext.Items[
                SessionAuthorizationMiddleware.UserIdKey]!;

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user is null)
                return Unauthorized();

            if (user.Role != Enums.UserRole.Teacher &&
                user.Role != Enums.UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden, new DefaultException
                {
                    Message = "Kierunkami studiów może zarządzać tylko nauczyciel lub administrator."
                });

            var field = await _db.FieldsOfStudy
                .FirstOrDefaultAsync(x => x.Id == id);

            if (field is null)
                return NotFound();

            string name = request.Name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Nazwa kierunku jest wymagana.");

            bool exists = await _db.FieldsOfStudy
                .AnyAsync(x => x.Name == name && x.Id != id);

            if (exists)
                return Conflict("Kierunek o podanej nazwie już istnieje.");

            field.Name = name;

            await _db.SaveChangesAsync();

            return Ok(new FieldOfStudyResponse
            {
                Id = field.Id,
                Name = field.Name
            });
        }

        // Usuwanie kierunku
        [HttpDelete("{id}")]
        [SessionAuthorize]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = (int)HttpContext.Items[
                SessionAuthorizationMiddleware.UserIdKey]!;

            var user = await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user is null)
                return Unauthorized();

            if (user.Role != Enums.UserRole.Teacher &&
                user.Role != Enums.UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden, new DefaultException
                {
                    Message = "Kierunkami studiów może zarządzać tylko nauczyciel lub administrator."
                });

            var field = await _db.FieldsOfStudy
                .FirstOrDefaultAsync(x => x.Id == id);

            if (field is null)
                return NotFound();

            bool isUsed = await _db.Syllabuses
                .AnyAsync(x => x.FieldOfStudyId == id);

            if (isUsed)
                return Conflict(
                    "Nie można usunąć kierunku, ponieważ jest przypisany do sylabusów.");

            _db.FieldsOfStudy.Remove(field);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
