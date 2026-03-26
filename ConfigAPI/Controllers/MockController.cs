using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api")]
public class MockController : ControllerBase
{
    [HttpGet("defaultfields/{entity}")]
    public IActionResult GetDefault(string entity)
    {
        return Ok(new List<string> { "Field1", "Field2", "Field3" });
    }

    [HttpGet("customfields/{entity}")]
    public IActionResult GetCustom(string entity)
    {
        return Ok(new List<string> { "CField1", "CField2" });
    }
}