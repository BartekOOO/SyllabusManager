using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Helpers;
using Syllabus.Api.Enums;
using Syllabus.Api.Responses;
using Syllabus.Api.Models;

namespace Syllabus.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public sealed class UserController : ControllerBase
    {
        private readonly SyllabusDbContext _db;

        public UserController(SyllabusDbContext db)
        {
            _db = db;
        }


        [HttpGet("role")]
        [SessionAuthorize]
        public async Task<ActionResult<Enums.UserRole>> GetRole()
        {
            int userId = (int)HttpContext.Items[Middlewares.SessionAuthorizationMiddleware.UserIdKey]!;
            var role = await _db.Users.Where(u => u.Id == userId)
                .Select(u => (Enums.UserRole?)u.Role).SingleOrDefaultAsync();

            return role is null ? Unauthorized() : Ok(role.Value);
        }

        private Task<bool> IsAdministratorAsync()
        {
            int userId = (int)HttpContext.Items[Middlewares.SessionAuthorizationMiddleware.UserIdKey]!;
            return _db.Users.AnyAsync(u => u.Id == userId && u.Role == UserRole.Administrator);
        }

        [HttpGet]
        [SessionAuthorize]
        public async Task<ActionResult<List<UserResponse>>> GetUsers()
        {
            if (!await IsAdministratorAsync())
                return StatusCode(StatusCodes.Status403Forbidden);

            var users = await _db.Users
                .Where(u => u.Role == UserRole.Student || u.Role == UserRole.Teacher)
                .OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ThenBy(u => u.Email)
                .Select(u => new UserResponse(u.Id, u.FirstName, u.LastName, u.Email, u.Role))
                .ToListAsync();
            return Ok(users);
        }

        [HttpPut("{id:int}/role")]
        [SessionAuthorize]
        public async Task<ActionResult<UserResponse>> ChangeRole(int id, Requests.ChangeUserRoleRequest request)
        {
            if (!await IsAdministratorAsync())
                return StatusCode(StatusCodes.Status403Forbidden);
            if (request.Role is not (UserRole.Student or UserRole.Teacher))
                return BadRequest(new DefaultException { Message = "Wybierz rolę studenta lub nauczyciela." });

            var user = await _db.Users.SingleOrDefaultAsync(u => u.Id == id);
            if (user is null)
                return NotFound(new DefaultException { Message = "Nie znaleziono użytkownika." });
            if (user.Role is not (UserRole.Student or UserRole.Teacher))
                return StatusCode(StatusCodes.Status403Forbidden, new DefaultException
                {
                    Message = "Rolę administratora można zmienić tylko w bazie danych."
                });

            user.Role = request.Role.Value;
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new DefaultException { Message = "Dane konta zmieniły się. Odśwież listę użytkowników." });
            }
            return Ok(new UserResponse(user.Id, user.FirstName, user.LastName, user.Email, user.Role));
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(
            Requests.LoginRequest request)
        {
            User? user = await _db
                .Users.FirstOrDefaultAsync(x => x.Email == request.Email);

            if (user is null)
                throw new Exception("Niepoprawne dane logowania");

            var correctPassword = HashHelper.VerifyPassword(request.Password, user.PasswordHash);

            if(!correctPassword)
                throw new Exception("Niepoprawne dane logowania");

            string session = Guid.NewGuid().ToString();

            SessionStore.Sessions[session] = user.Id;

            return Ok(session);
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(
            Requests.RegisterUserRequest request)
        {
            User? user = await _db
                .Users.FirstOrDefaultAsync(x => x.Email == request.Email);

            if (user is not null)
                throw new Exception("Użytkownik o podanym adresie email już istnieje");

            var passwordHash = HashHelper.HashPassword(request.Password);

            user = new User
            {
                Email = request.Email,
                PasswordHash = passwordHash,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = Enums.UserRole.Student
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(user.Id);
        }
    }
}
