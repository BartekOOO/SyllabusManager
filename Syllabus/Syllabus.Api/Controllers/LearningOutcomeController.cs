
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostêpnia operacje dotycz¹ce efektów uczenia siê.</summary>
    [ApiController]
    [Route("api/learning-outcomes")]
    public sealed class LearningOutcomeController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public LearningOutcomeController(SyllabusDbContext db)
        {
            _db = db;
        }

        /// <summary>Zwraca wszystkie efekty uczenia siê.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningOutcomeResponse>>> GetAll()
        {
            List<LearningOutcomeResponse> outcomes = await _db.LearningOutcomes
                .AsNoTracking()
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

        /// <summary>Zwraca efekt uczenia siê po ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<LearningOutcomeResponse>> GetById(int id)
        {
            var outcome = await _db.LearningOutcomes
                .AsNoTracking()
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
                    Message = "Nie znaleziono efektu uczenia siê."
                });

            return Ok(outcome);
        }

        /// <summary>Dodaje nowy efekt uczenia siê.</summary>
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
                    Message = "U¿ytkownik nie istnieje."
                });

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e dodaæ efekt uczenia siê."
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
                    Message = "Podano nieprawid³owe dane efektu uczenia siê."
                });

            bool syllabusExists = await _db.Syllabuses
                .AnyAsync(syllabus => syllabus.Id == request.SyllabusId);

            if (!syllabusExists)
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
                    Message = "Efekt uczenia siê o takim symbolu ju¿ istnieje dla tego sylabusa."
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

        /// <summary>Edytuje istniej¹cy efekt uczenia siê.</summary>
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
                    Message = "U¿ytkownik nie istnieje."
                });

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e edytowaæ efekt uczenia siê."
                    });

            var outcome = await _db.LearningOutcomes
                .FirstOrDefaultAsync(item => item.Id == id);

            if (outcome is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono efektu uczenia siê."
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
                    Message = "Podano nieprawid³owe dane efektu uczenia siê."
                });

            bool syllabusExists = await _db.Syllabuses
                .AnyAsync(syllabus => syllabus.Id == request.SyllabusId);

            if (!syllabusExists)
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
                    Message = "Efekt uczenia siê o takim symbolu ju¿ istnieje dla tego sylabusa."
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

        /// <summary>Usuwa efekt uczenia siê.</summary>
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
                    Message = "U¿ytkownik nie istnieje."
                });

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e usun¹æ efekt uczenia siê."
                    });

            var outcome = await _db.LearningOutcomes
                .FirstOrDefaultAsync(item => item.Id == id);

            if (outcome is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono efektu uczenia siê."
                });

            _db.LearningOutcomes.Remove(outcome);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
