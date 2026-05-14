## First Real CRUD (In-Memory Users), No database
We will simulate a database using a simple list.
Understand CRUD before SQL Server

## Create a Model (User)
Inside your project, create folder: Models just like Controllers
Create User.cs file in this folder

namespace EnterpriseERP.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}

This is data structure. This is NOT database yet — just a blueprint.

## Create Controller (CRUD Logic)
Create file: UserController.cs in Controllers folder, Already has HelloController.cs
It will become UserController → User → /api/user as HelloController → Hello → /api/hello

## UserController.cs code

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
    }
}

## Now we have: 
Model User.cs → structure of data
Controller UserController.cs → logic layer
Route /api/user
GET API Returns list of users

Here when in the browser (client) we request http://localhost:5104/api/User to server, server automatically calls GetAllUsers() function which currently just return users data in JSON format to browser (client). We can add our code and logic in this function

## private static List<User> users = new List<User>
File = box (User.cs) File name does NOT matter (it can be xxxx.cs)
Class = actual object inside box (User)
List<User> = collection of those objects