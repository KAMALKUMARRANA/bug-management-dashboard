using BugManagement.Application.DTOs;
using BugManagement.Application.Interfaces;
using BugManagement.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace BugManagement.API.Controllers
{
    

    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private readonly IBugService _service;
        private readonly ILogger<BugsController> _logger;

        public BugsController(IBugService service, ILogger<BugsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] BugStatus? status)
        {
            var result = status.HasValue
                ? await _service.GetByStatusAsync(status.Value)
                : await _service.GetAllAsync();

            return Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var summary = await _service.GetSummaryAsync();
            return Ok(summary);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var bug = await _service.GetByIdAsync(id);
            // Return 404 if not found — don't expose "null"
            return bug is null ? NotFound(new { message = $"Bug #{id} not found." }) : Ok(bug);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBugDto dto)
        {
            // ModelState validation runs automatically because of [ApiController]
            var created = await _service.CreateAsync(dto);
            // 201 Created with Location header pointing to the new resource
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBugDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            return updated is null ? NotFound(new { message = $"Bug #{id} not found." }) : Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = $"Bug #{id} not found." });
        }
    }
}
