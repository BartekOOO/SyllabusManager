
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Enums;
using Syllabus.Api.Middlewares;
using Syllabus.Api.Models;
using Syllabus.Api.Requests;
using Syllabus.Api.Responses;

namespace Syllabus.Api.Controllers
{
    /// <summary>Udostêpnia operacje dotycz¹ce nak³adu pracy.</summary>
    [ApiController]
    [Route("api/syllabus-workloads")]
    public sealed class SyllabusWorkloadController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public SyllabusWorkloadController(SyllabusDbContext db)
        {
            _db = db;
        }

        /// <summary>Zwraca wszystkie pozycje nak³adu pracy.</summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SyllabusWorkloadResponse>>> GetAll()
        {
            List<SyllabusWorkloadResponse> workloads = await _db.SyllabusWorkloads
                .AsNoTracking()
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

        /// <summary>Zwraca pozycjê nak³adu pracy po ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SyllabusWorkloadResponse>> GetById(int id)
        {
            var workload = await _db.SyllabusWorkloads
                .AsNoTracking()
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
                    Message = "Nie znaleziono pozycji nak³adu pracy."
                });

            return Ok(workload);
        }

        /// <summary>Dodaje now¹ pozycjê nak³adu pracy.</summary>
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
                    Message = "U¿ytkownik nie istnieje."
                });

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e dodaæ nak³ad pracy."
                    });

            string activity = request.Activity?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(activity) ||
                activity.Length > 300 ||
                request.Hours < 0 ||
                !Enum.IsDefined(request.StudyMode))
                return BadRequest(new DefaultException
                {
                    Message = "Podano nieprawid³owe dane nak³adu pracy."
                });

            bool syllabusExists = await _db.Syllabuses
                .AnyAsync(syllabus => syllabus.Id == request.SyllabusId);

            if (!syllabusExists)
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
                    Message = "Taka pozycja nak³adu pracy ju¿ istnieje dla tego sylabusa i formy studiów."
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

        /// <summary>Edytuje istniej¹c¹ pozycjê nak³adu pracy.</summary>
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
                    Message = "U¿ytkownik nie istnieje."
                });

            if (user.Role != UserRole.Teacher &&
                user.Role != UserRole.Administrator)
                return StatusCode(StatusCodes.Status403Forbidden,
                    new DefaultException
                    {
                        Message = "Tylko nauczyciel lub administrator mo¿e edytowaæ nak³ad pracy."
                    });

            var workload = await _db.SyllabusWorkloads
                .FirstOrDefaultAsync(workload => workload.Id == id);

            if (workload is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono pozycji nak³adu pracy."
                });

            string activity = request.Activity?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(activity) ||
                activity.Length > 300 ||
                request.Hours < 0 ||
                !Enum.IsDefined(request.StudyMode))
                return BadRequest(new DefaultException
                {
                    Message = "Podano nieprawid³owe dane nak³adu pracy."
                });

            bool syllabusExists = await _db.Syllabuses
                .AnyAsync(syllabus => syllabus.Id == request.SyllabusId);

            if (!syllabusExists)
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
                    Message = "Taka pozycja nak³adu pracy ju¿ istnieje."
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

        /// <summary>Usuwa pozycjê nak³adu pracy.</summary>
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
                        Message = "Tylko nauczyciel lub administrator mo¿e usun¹æ nak³ad pracy."
                    });

            var workload = await _db.SyllabusWorkloads
                .FirstOrDefaultAsync(workload => workload.Id == id);

            if (workload is null)
                return NotFound(new DefaultException
                {
                    Message = "Nie znaleziono pozycji nak³adu pracy."
                });

            _db.SyllabusWorkloads.Remove(workload);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
