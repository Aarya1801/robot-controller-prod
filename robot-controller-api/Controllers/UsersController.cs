using Microsoft.AspNetCore.Mvc;
using robot_controller_api.Models;
using robot_controller_api.Persistence;

namespace robot_controller_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserDataAccess _userDataAccess;
        public UsersController(UserDataAccess userDataAccess)
        {
            _userDataAccess = userDataAccess;
        }

        // 1. GET /users - Get all users
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_userDataAccess.GetAll());
        }

        // 2. GET /users/admin - Get users in Admin role
        [HttpGet("admin")]
        public IActionResult GetAdmins()
        {
            return Ok(_userDataAccess.GetAdmins());
        }

        // 3. GET /users/{id} - Get user by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _userDataAccess.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // 4. POST /users - Register new user
        [HttpPost]
        public IActionResult Register([FromBody] UserModel user)
        {
            if (_userDataAccess.GetByEmail(user.Email) != null)
                return Conflict("Email already exists.");
            user.CreatedDate = DateTime.Now;
            user.ModifiedDate = DateTime.Now;
            // Hash the password
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<UserModel>();
            user.PasswordHash = hasher.HashPassword(user, user.PasswordHash);
            _userDataAccess.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        // 5. PUT /users/{id} - Update user (except password/email)
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UserModel updated)
        {
            var user = _userDataAccess.GetById(id);
            if (user == null) return NotFound();
            user.FirstName = updated.FirstName;
            user.LastName = updated.LastName;
            user.Description = updated.Description;
            user.Role = updated.Role;
            user.ModifiedDate = DateTime.Now;
            _userDataAccess.Update(user);
            return NoContent();
        }

        // 6. DELETE /users/{id} - Delete user
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _userDataAccess.GetById(id);
            if (user == null) return NotFound();
            _userDataAccess.Delete(id);
            return NoContent();
        }

        // 7. PATCH /users/{id} - Update email and password
        [HttpPatch("{id}")]
        public IActionResult UpdateEmailPassword(int id, [FromBody] LoginModel login)
        {
            var user = _userDataAccess.GetById(id);
            if (user == null) return NotFound();
            user.Email = login.Email;
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<UserModel>();
            user.PasswordHash = hasher.HashPassword(user, login.Password);
            user.ModifiedDate = DateTime.Now;
            _userDataAccess.Update(user);
            return NoContent();
        }

        // 8. POST /users/login - Login endpoint
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var user = _userDataAccess.GetByEmail(login.Email);
            if (user == null) return Unauthorized();
            var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<UserModel>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
            if (result == Microsoft.AspNetCore.Identity.PasswordVerificationResult.Failed)
                return Unauthorized();
            return Ok(user);
        }
    }
}
