using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseAuthorization();
app.MapControllers();

app.Run();

[ApiController]
[Route("api")]
public class HelloController : ControllerBase
{
    [HttpGet("hello")]
    public IActionResult GetHello()
    {
        return Ok(new
        {
            status = "success",
            message = "Hello from .NET Backend!",
            time = DateTime.Now
        });
    }
}

[ApiController]
[Route("api")]
public class UsersController : ControllerBase
{
    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        var users = new[]
        {
            new { id = 1, name = "Nguyen Van A", email = "a@example.com" },
            new { id = 2, name = "Tran Thi B", email = "b@example.com" },
            new { id = 3, name = "Le Van C", email = "c@example.com" }
        };

        return Ok(users);
    }
}

[ApiController]
[Route("api")]
public class HealthController : ControllerBase
{
    [HttpGet("health")]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            status = "healthy",
            service = ".NET Backend",
            timestamp = DateTime.Now
        });
    }
}
