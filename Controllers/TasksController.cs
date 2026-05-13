using Microsoft.AspNetCore.Mvc;
using TaskApp.Application.Dtos;
using TaskApp.Application.Interfaces;

namespace TaskApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var tasks = await _service.GetAllAsync(cancellationToken);

            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest("Task id must be greater than zero.");
            }

            var task = await _service.GetByIdAsync(id, cancellationToken);

            if (task is null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateTaskItemDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var created = await _service.CreateAsync(dto, cancellationToken);

            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateTaskItemDto dto,
            CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest("Task id must be greater than zero.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _service.UpdateAsync(id, dto, cancellationToken);

            if (updated is null)
            {
                return NotFound();
            }

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0)
            {
                return BadRequest("Task id must be greater than zero.");
            }

            var deleted = await _service.DeleteAsync(id, cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
     [HttpGet("simulate-data-error")]
        public async Task<IActionResult> SimulateDataAccessError(CancellationToken cancellationToken)
        {
            await _service.SimulateDataAccessErrorAsync(cancellationToken);

            return Ok();
        }
    }
}
