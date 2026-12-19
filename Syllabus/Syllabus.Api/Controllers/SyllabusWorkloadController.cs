
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostępnia operacje dotyczące nakładu pracy.</summary>
    [ApiController]
    [Route("api/syllabus-workloads")]
    public sealed class SyllabusWorkloadController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public SyllabusWorkloadController(SyllabusDbContext db)
        {
            _db = db;
        }

        /// <summary>Zwraca wszystkie pozycje nakładu pracy.</summary>
        [SessionAuthorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SyllabusWorkloadResponse>>> GetAll()
        {
            var visible = _db.VisibleSyllabuses(HttpContext);
            List<SyllabusWorkloadResponse> workloads = await _db.SyllabusWorkloads
                .AsNoTracking()
                .Where(row => visible.Any(s => s.Id == row.SyllabusId))
                .OrderBy(workload => workload.SyllabusId)
                .ThenBy(workload => workload.StudyMode)
                .Select(workload => new SyllabusWorkloadResponse
                {
                    Id = workload.Id,
                    SyllabusId = workload.SyllabusId,
                    StudyMode = workload.StudyMode,
                    Activity = workload.Activity,
                    Hours = workload.Hours
                })
                .ToListAsync();

            return Ok(workloads);
        }

        /// <summary>Zwraca pozycję nakładu pracy po ID.</summary>
        [SessionAuthorize]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SyllabusWorkloadResponse>> GetById(int id)
        {
            var visible = _db.VisibleSyllabuses(HttpContext);
            var workload = await _db.SyllabusWorkloads
                .AsNoTracking()
                .Where(row => visible.Any(s => s.Id == row.SyllabusId))
                .Where(workload => workload.Id == id)
                .Select(workload => new SyllabusWorkloadResponse
                {
                    Id = workload.Id,
                    SyllabusId = workload.SyllabusId,
                    StudyMode = workload.StudyMode,
                    Activity = workload.Activity,
                    Hours = workload.Hours
                })
                .FirstOrDefaultAsync();

            if (workload is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono pozycji nakładu pracy."
                });

            return Ok(workload);
        }

        /// <summary>Dodaje nową pozycję nakładu pracy.</summary>
        [HttpPost]
        [SessionAuthorize]
        public async Task<ActionResult<SyllabusWorkloadResponse>> Create(
            CreateSyllabusWorkloadRequest request)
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
                        Message = "Tylko nauczyciel lub administrator może dodać nakład pracy."
                    });

            string activity = request.Activity?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(activity) ||
                activity.Length > 300 ||
                request.Hours < 0 ||
                !Enum.IsDefined(request.StudyMode))
                return BadRequest(new DefaultException
                {
                    Message = "Podano nieprawidłowe dane nakładu pracy."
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

            bool workloadExists = await _db.SyllabusWorkloads.AnyAsync(
                workload =>
                    workload.SyllabusId == request.SyllabusId &&
                    workload.StudyMode == request.StudyMode &&
                    workload.Activity == activity);

            if (workloadExists)
                return Conflict(new DefaultException
                {
                    Message = "Taka pozycja nakładu pracy już istnieje dla tego sylabusa i formy studiów."
                });

            var workload = new SyllabusWorkload
            {
                SyllabusId = request.SyllabusId,
                StudyMode = request.StudyMode,
                Activity = activity,
                Hours = request.Hours
            };

            _db.SyllabusWorkloads.Add(workload);
            await _db.SaveChangesAsync();

            var response = new SyllabusWorkloadResponse
            {
                Id = workload.Id,
                SyllabusId = workload.SyllabusId,
                StudyMode = workload.StudyMode,
                Activity = workload.Activity,
                Hours = workload.Hours
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = workload.Id },
                response);
        }

        /// <summary>Edytuje istniejącą pozycję nakładu pracy.</summary>
        [HttpPut("{id:int}")]
        [SessionAuthorize]
        public async Task<ActionResult<SyllabusWorkloadResponse>> Update(
            int id,
            UpdateSyllabusWorkloadRequest request)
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
                        Message = "Tylko nauczyciel lub administrator może edytować nakład pracy."
                    });

            var workload = await _db.SyllabusWorkloads
                .FirstOrDefaultAsync(workload => workload.Id == id);

            if (workload is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono pozycji nakładu pracy."
                });

            string activity = request.Activity?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(activity) ||
                activity.Length > 300 ||
                request.Hours < 0 ||
                !Enum.IsDefined(request.StudyMode))
                return BadRequest(new DefaultException
                {
                    Message = "Podano nieprawidłowe dane nakładu pracy."
                });

            var status = await _db.Syllabuses.Where(s => s.Id == request.SyllabusId)
                .Select(s => (SyllabusStatus?)s.Status).SingleOrDefaultAsync();

            if (status == SyllabusStatus.Archived ||
                (workload.SyllabusId != request.SyllabusId && await _db.Syllabuses.AnyAsync(
                    s => s.Id == workload.SyllabusId && s.Status == SyllabusStatus.Archived)))
                return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

            if (status is null)
                return BadRequest(new DefaultException
                {
                    Message = "Podany sylabus nie istnieje."
                });

            bool duplicateExists = await _db.SyllabusWorkloads.AnyAsync(
                item =>
                    item.Id != id &&
                    item.SyllabusId == request.SyllabusId &&
                    item.StudyMode == request.StudyMode &&
                    item.Activity == activity);

            if (duplicateExists)
                return Conflict(new DefaultException
                {
                    Message = "Taka pozycja nakładu pracy już istnieje."
                });

            workload.SyllabusId = request.SyllabusId;
            workload.StudyMode = request.StudyMode;
            workload.Activity = activity;
            workload.Hours = request.Hours;

            await _db.SaveChangesAsync();

            return Ok(new SyllabusWorkloadResponse
            {
                Id = workload.Id,
                SyllabusId = workload.SyllabusId,
                StudyMode = workload.StudyMode,
                Activity = workload.Activity,
                Hours = workload.Hours
            });
        }

        /// <summary>Usuwa pozycję nakładu pracy.</summary>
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
                        Message = "Tylko nauczyciel lub administrator może usunąć nakład pracy."
                    });

            var workload = await _db.SyllabusWorkloads
                .FirstOrDefaultAsync(workload => workload.Id == id);

            if (workload is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono pozycji nakładu pracy."
                });

            if (await _db.Syllabuses.AnyAsync(s => s.Id == workload.SyllabusId && s.Status == SyllabusStatus.Archived))
                return Conflict(new DefaultException { Message = "Zarchiwizowany sylabus jest tylko do odczytu." });

            _db.SyllabusWorkloads.Remove(workload);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
