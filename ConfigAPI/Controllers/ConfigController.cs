using Microsoft.AspNetCore.Mvc;
using ConfigAPI.Services;
using ConfigAPI.Models;

namespace ConfigAPI.Controllers
{
    [ApiController]
    [Route("api/config")]
    public class ConfigController : ControllerBase
    {
        private readonly ConfigService _service;

        public ConfigController(ConfigService service)
        {
            _service = service;
        }

        // ✅ GET CONFIG
        [HttpGet("{entity}")]
        public async Task<IActionResult> Get(string entity)
        {
            // 🔹 VALIDATION
            if (string.IsNullOrWhiteSpace(entity))
                return BadRequest(new { message = "Entity is required" });

            try
            {
                var result = await _service.GetConfig(entity);

                if (result == null || !result.Any())
                    return NotFound(new { message = "No data found" });

                return Ok(result);
            }
            catch (Exception ex)
            {
                // 🔹 Proper error response
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        }

        // ✅ SAVE CONFIG (UPSERT)
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] List<EntityResponse> request)
        {
            // 🔹 VALIDATION
            if (request == null || !request.Any())
                return BadRequest(new { message = "Request cannot be empty" });

            if (request.Any(x => string.IsNullOrWhiteSpace(x.EntityName)))
                return BadRequest(new { message = "EntityName is required" });

            if (request.Any(x => x.Fields == null || !x.Fields.Any()))
                return BadRequest(new { message = "Fields cannot be empty" });

            if (request.SelectMany(x => x.Fields)
                       .Any(f => string.IsNullOrWhiteSpace(f.Field)))
                return BadRequest(new { message = "Field name is required" });

            try
            {
                await _service.SaveConfig(request);

                // ✅ FIXED RESPONSE (REST STANDARD)
                return Ok(new { message = "Saved Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        }
    }
}