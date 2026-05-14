using Microsoft.AspNetCore.Mvc;
using EnterpriseERP.API.Models;

namespace EnterpriseERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        // Temporary "database"
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Name = "Ali", Email = "ali@test.com" },
            new User { Id = 2, Name = "Sara", Email = "sara@test.com" }
        };

        // GET: api/user
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(users);
        }

        // GET: api/user/id
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)           
            {
                return NotFound("User not found"); // 404
            }

            return Ok(user);
        }

        // POST:
        [HttpPost]
        public IActionResult CreateUser(User user)
        {
            users.Add(user);
            return Ok(users);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            var existingUser = users.FirstOrDefault(u => u.Id == id);

            if (existingUser == null)
            {
                return NotFound("User not found"); // 404
            }

            existingUser.Name = updatedUser.Name;
            existingUser.Email = updatedUser.Email;

            return Ok(existingUser);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            users.Remove(user);

            return Ok("User deleted successfully");
        }        

    }
}