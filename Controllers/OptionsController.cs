using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestionnaireApi.Data;
using QuestionnaireApi.Models;

namespace QuestionnaireApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OptionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OptionsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Option>>> GetOptions()
        {
            return await _context.Options.Include(o => o.Question).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Option>> GetOption(int id)
        {
            var option = await _context.Options.FindAsync(id);
            if (option == null)
                return NotFound();
            return option;
        }

        [HttpPost]
        public async Task<ActionResult<Option>> CreateOption(Option option)
        {
            _context.Options.Add(option);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOption), new { id = option.Id }, option);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOption(int id, Option option)
        {
            if (id != option.Id)
                return BadRequest();

            _context.Entry(option).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(option);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOption(int id)
        {
            var option = await _context.Options.FindAsync(id);
            if (option == null)
                return NotFound();

            _context.Options.Remove(option);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
