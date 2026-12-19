
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostępnia operacje dotyczące efektów uczenia się.</summary>
    [ApiController]
    [Route("api/learning-outcomes")]
    public sealed class LearningOutcomeController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public LearningOutcomeController(SyllabusDbContext db)
        {
            _db = db;
        }

        /// <summary>Zwraca wszystkie efekty uczenia się.</summary>
        [SessionAuthorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningOutcomeResponse>>> GetAll()
        {
            var visible = _db.VisibleSyllabuses(HttpContext);
            List<LearningOutcomeResponse> outcomes = await _db.LearningOutcomes
                .AsNoTracking()
                .Where(row => visible.Any(s => s.Id == row.SyllabusId))
                .OrderBy(item => item.SyllabusId)
                .ThenBy(item => item.Symbol)
                .Select(item => new LearningOutcomeResponse
                {
                    Id = item.Id,
                    SyllabusId = item.SyllabusId,
                    Symbol = item.Symbol,
                    Category = item.Category,
                    Description = item.Description,
                    ProgramOutcomeCodes = item.ProgramOutcomeCodes,
                    VerificationMethod = item.VerificationMethod
                })
                .ToListAsync();

            return Ok(outcomes);
        }

        /// <summary>Zwraca efekt uczenia się po ID.</summary>
        [SessionAuthorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LearningOutcomeResponse>> GetById(int id)
        {
            var visible = _db.VisibleSyllabuses(HttpContext);
            var outcome = await _db.LearningOutcomes
                .AsNoTracking()
                .Where(row => visible.Any(s => s.Id == row.SyllabusId))
                .Where(item => item.Id == id)
                .Select(item => new LearningOutcomeResponse
                {
                    Id = item.Id,
                    SyllabusId = item.SyllabusId,
                    Symbol = item.Symbol,
                    Category = item.Category,
                    Description = item.Description,
                    ProgramOutcomeCodes = item.ProgramOutcomeCodes,
                    VerificationMethod = item.VerificationMethod
                })
                .FirstOrDefaultAsync();

            if (outcome is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono efektu uczenia się."
                });

            return Ok(outcome);
        }

        /// <summary>Dodaje nowy efekt uczenia się.</summary>
        [HttpPost]
        [SessionAuthorize]
        public async Task<ActionResult<LearningOutcomeResponse>> Create(
            CreateLearningOutcomeRequest request)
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
                        Message = "Tylko nauczyciel lub administrator może dodać efekt uczenia się."
                    });

            string symbol = request.Symbol?.Trim() ?? "";
            string description = request.Description?.Trim() ?? "";
            string programOutcomeCodes = request.ProgramOutcomeCodes?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(symbol) ||
                symbol.Length > 20 ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(programOutcomeCodes) ||
                programOutcomeCodes.Length > 200 ||
                !Enum.IsDefined(request.Category))
                return BadRequest(new DefaultException
                {
                    Message = "Podano nieprawidłowe dane efektu uczenia się."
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

            bool outcomeExists = await _db.LearningOutcomes.AnyAsync(
                item =>
                    item.SyllabusId == request.SyllabusId &&
                    item.Symbol == symbol);

            if (outcomeExists)
                return Conflict(new DefaultException
                {
                    Message = "Efekt uczenia się o takim symbolu już istnieje dla tego sylabusa."
                });

            var outcome = new LearningOutcome
            {
                SyllabusId = request.SyllabusId,
                Symbol = symbol,
                Category = request.Category,
                Description = description,
                ProgramOutcomeCodes = programOutcomeCodes,
                VerificationMethod = request.VerificationMethod?.Trim()
            };

            _db.LearningOutcomes.Add(outcome);
            await _db.SaveChangesAsync();

            var response = new LearningOutcomeResponse
            {
                Id = outcome.Id,
                SyllabusId = outcome.SyllabusId,
                Symbol = outcome.Symbol,
                Category = outcome.Category,
                Description = outcome.Description,
                ProgramOutcomeCodes = outcome.ProgramOutcomeCodes,
                VerificationMethod = outcome.VerificationMethod
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = outcome.Id },
                response);
        }

        /// <summary>Edytuje istniejący efekt uczenia się.</summary>
        [HttpPut("{id:int}")]
        [SessionAuthorize]
        public async Task<ActionResult<LearningOutcomeResponse>> Update(
            int id,
            UpdateLearningOutcomeRequest request)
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
                        Message = "Tylko nauczyciel lub administrator może edytować efekt uczenia się."
                    });

            var outcome = await _db.LearningOutcomes
                .FirstOrDefaultAsync(item => item.Id == id);

            if (outcome is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono efektu uczenia się."
                });

            string symbol = request.Symbol?.Trim() ?? "";
            string description = request.Description?.Trim() ?? "";
            string programOutcomeCodes = request.ProgramOutcomeCodes?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(symbol) ||
                symbol.Length > 20 ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(programOutcomeCodes) ||
                programOutcomeCodes.Length > 200 ||
                !Enum.IsDefined(request.Category))
                return BadRequest(new DefaultException
                {
                    Message = "Podano nieprawidłowe dane efektu uczenia się."
                });

            var status = await _db.Syllabuses.Where(s => s.Id == request.SyllabusId)
                .Select(s => (SyllabusStatus?)s.Status).SingleOrDefaultAsync();

            if (status == SyllabusStatus.Archived ||
                (outcome.SyllabusId != request.SyllabusId && await _db.Syllabuses.AnyAsync(
                    s => s.Id == outcome.SyllabusId && s.Status == SyllabusStatus.Archived)))
                return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

            if (status is null)
                return BadRequest(new DefaultException
                {
                    Message = "Podany sylabus nie istnieje."
                });

            bool duplicateExists = await _db.LearningOutcomes.AnyAsync(
                item =>
                    item.Id != id &&
                    item.SyllabusId == request.SyllabusId &&
                    item.Symbol == symbol);

            if (duplicateExists)
                return Conflict(new DefaultException
                {
                    Message = "Efekt uczenia się o takim symbolu już istnieje dla tego sylabusa."
                });

            outcome.SyllabusId = request.SyllabusId;
            outcome.Symbol = symbol;
            outcome.Category = request.Category;
            outcome.Description = description;
            outcome.ProgramOutcomeCodes = programOutcomeCodes;
            outcome.VerificationMethod = request.VerificationMethod?.Trim();

            await _db.SaveChangesAsync();

            return Ok(new LearningOutcomeResponse
            {
                Id = outcome.Id,
                SyllabusId = outcome.SyllabusId,
                Symbol = outcome.Symbol,
                Category = outcome.Category,
                Description = outcome.Description,
                ProgramOutcomeCodes = outcome.ProgramOutcomeCodes,
                VerificationMethod = outcome.VerificationMethod
            });
        }

        /// <summary>Usuwa efekt uczenia się.</summary>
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
                        Message = "Tylko nauczyciel lub administrator może usunąć efekt uczenia się."
                    });

            var outcome = await _db.LearningOutcomes
                .FirstOrDefaultAsync(item => item.Id == id);

            if (outcome is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono efektu uczenia się."
                });

            if (await _db.Syllabuses.AnyAsync(s => s.Id == outcome.SyllabusId && s.Status == SyllabusStatus.Archived))
                return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

            _db.LearningOutcomes.Remove(outcome);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
