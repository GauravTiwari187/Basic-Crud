using Form.Application.Interface;
using Microsoft.AspNetCore.Mvc;
using Form.Application.Dto;

namespace Form.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormsController : ControllerBase
    {
        private readonly IFormService _formService;

        public FormsController(IFormService formService)
        {
            _formService = formService;
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FormDto dto)
        {
            var created = await _formService.CreateAsync(dto);
            return Ok(created);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var forms = await _formService.GetAllAsync();
            return Ok(forms);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var form = await _formService.GetByIdAsync(id);
            if (form == null)
                return NotFound();

            return Ok(form);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] FormDto dto)
        {
            var updated = await _formService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _formService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        } 
    }
}