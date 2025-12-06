using Microsoft.AspNetCore.Mvc;
using TestProject.Models;

namespace TestProject.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }

    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        {
            Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            TemperatureC = Random.Shared.Next(-20, 55),
            Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        })
        .ToArray();
    }
    [HttpGet("Hello")]
    public IActionResult Hello() =>
        Ok(new { value = "Hiiiiloooo Wurrrrlddd!!!!!!!!!!!" });

    [HttpGet("Student")]
    public IActionResult FirstName() =>
        Ok(new { Name = "Rydner", Lastname = "Obeal", Course = "BSIT32E1" });

    [HttpPost("Hello")]
    public IActionResult HelloPost([FromBody] HelloPostRequest greeting) =>
        Ok(new { value = greeting });

    [HttpPut("Hello")]
    public IActionResult HelloPut([FromBody] HelloPutRequest greeting)
    {
        return Ok(new
        {
            Name = greeting.Name,
            DateNow = DateTime.Now
        });
    }

    [HttpGet("Hello/{name}")]
    public IActionResult Hello(string name) => Ok(new { value = "Hello" + name});

    [HttpGet("Hello")]
    public IActionResult HelloAgain([FromQuery] string name) => Ok(new {value = "Hello again" + name});

    [HttpDelete("Hello")]
    public IActionResult Hello(int id) => BadRequest(new { id, message = "id not fount." });

}
    