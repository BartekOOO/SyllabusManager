using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Syllabus.Api.Helpers;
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
                Role = Enums.UserRole.Teacher
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(user.Id);
        }
    }
}
