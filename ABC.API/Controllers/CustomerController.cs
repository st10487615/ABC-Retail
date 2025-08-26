using Microsoft.AspNetCore.Mvc;
using ABC.API.Repositories;
using ABC.API.Models;
using ABC.API.Dtos;

namespace ABC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerRepository _repo;

        public CustomersController(CustomerRepository repo) => _repo = repo;

        // GET: /api/customers
        [HttpGet]
        public async Task<ActionResult<List<CustomerReadDto>>> GetAll()
        {
            var items = await _repo.GetAllAsync();
            var dto = items.Select(MapToReadDto).ToList();
            return Ok(dto);
        }

        // GET: /api/customers/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerReadDto>> GetById(string id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity is null) return NotFound();
            return Ok(MapToReadDto(entity));
        }

        // POST: /api/customers
        [HttpPost]
        public async Task<ActionResult<CustomerReadDto>> Create([FromBody] CustomerCreateDto input)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var entity = new CustomerEntity
            {
                FirstName = input.FirstName.Trim(),
                LastName = input.LastName.Trim(),
                Email = input.Email.Trim().ToLowerInvariant()
            };

            await _repo.AddAsync(entity);
            var dto = MapToReadDto(entity);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        // PUT: /api/customers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CustomerCreateDto input)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var entity = await _repo.GetByIdAsync(id);
            if (entity is null) return NotFound();

            entity.FirstName = input.FirstName.Trim();
            entity.LastName = input.LastName.Trim();
            entity.Email = input.Email.Trim().ToLowerInvariant();

            await _repo.UpdateAsync(entity);
            return NoContent();
        }

        // DELETE: /api/customers/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();
            await _repo.DeleteAsync(id);
            return NoContent();
        }

        private static CustomerReadDto MapToReadDto(CustomerEntity e) => new()
        {
            Id = e.RowKey,
            FirstName = e.FirstName,
            LastName = e.LastName,
            Email = e.Email
        };
    }
}
