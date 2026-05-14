## Creating and Building ASP.NET Core 7.0 WebAPI project in VS CODE

## Open terminal (PowerShell or CMD) and run:
dotnet --version [output 7.0.400]
dotnet --list-sdks [7.0.400 [C:\Program Files\dotnet\sdk]]

## Step 1 — Create a Clean Project From Zero
Create a clean workspace folder. [D:\VS2022_PROJECTS] 
Inside this folder, open terminal and run:
dotnet new webapi -n EnterpriseERP.API --framework net7.0
cd EnterpriseERP.API
code . (VS Code Open)
Delete these to clear the project, if they exist
(1) WeatherForecast.cs
(2) Controllers/WeatherForecastController.cs

## Check Project Structure
EnterpriseERP.API
│
├── Controllers
│
├── Properties
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── EnterpriseERP.API.csproj

## Basic Understanding
In .NET 7, most startup configuration moved into a single file: Program.cs
Initial file must look like following, plz compare, i added comments for understanding:

///////////////////////////////////////////////////////////////////////////
## Program.cs
## Prepare my web application [Configuration system, Logging, Dependency Injection, Services, Environment settings]
var builder = WebApplication.CreateBuilder(args);  

## Enable Controller-based APIs
builder.Services.AddControllers();

## Swagger creates API documentation UI, Instead of testing APIs manually, browser gives you: https://localhost:5001/swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

## This finalizes configuration. Application ready to start
var app = builder.Build();

## Only run Swagger during development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

## Automatically redirects: HTTP → HTTPS (Commint Initially For Local Testing). Later hosting SSL certificate will use this.
// app.UseHttpsRedirection();

## Authorization, Currently unused. Later when we add [JWT login, Roles, Permissions], this becomes important.
app.UseAuthorization();

## Find all controllers and activate their routes. Without this API endpoints won't work.
app.MapControllers();

## Starts web server.
app.Run();
///////////////////////////////////////////////////////////////////////////

## First Check
VS Code terminal -> dotnet run
After rerunning, open browser: http://localhost:xxxx/swagger
If opening swagger page (success)
VS Code terminal -> Ctrl+C to stop

## Create First Controller Manually
Create HelloController.cs in Controllers folder.
## Think of namespace like: Folder identity, It organizes code.
namespace EnterpriseERP.API.Controllers
## This tells .NET: This class is an API controller. Without it: Some features won’t work properly.
[ApiController]
## This creates URL route. [controller] automatically becomes: Hello because class name is: HelloController, So route becomes: /api/hello
ASP.NET Core applies a rule when replacing [controller] in [Route("api/[controller]")]
It does two things:
1. Removes “Controller”
HelloController → Hello
2. Converts route to lowercase by default
So: Hello → hello
Final result:
/api/hello
HelloController → Hello → /api/hello
[Route("api/[controller]")]
## Create an API controller named HelloController. ControllerBase gives useful API functionality.
public class HelloController : ControllerBase
## This endpoint handles: GET request, GET means: Fetch data Examples: Get user list, Get products, Get profile
[HttpGet]
## This is endpoint function. When API is called: api/hello this method runs.
public IActionResult GetMessage()
## Returns: JSON "Hello from Enterprise ERP API", Ok() means: HTTP Status: 200 OK (success)
return Ok("Hello from Enterprise ERP API");