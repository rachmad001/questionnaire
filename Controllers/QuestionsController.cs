using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestionnaireApi.Data;
using QuestionnaireApi.Models;

namespace QuestionnaireApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly string _uploadPath;

        public QuestionsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _uploadPath = Path.Combine(env.ContentRootPath, "Uploads");
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        // GET: api/questions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Question>>> GetQuestions()
        {
            return await _context.Questions.Include(q => q.Options).ToListAsync();
        }

        // GET: api/questions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Question>> GetQuestion(int id)
        {
            var question = await _context.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
                return NotFound();

            return question;
        }

        // POST: api/questions
        [HttpPost]
        [RequestSizeLimit(10_000_000)] // 10MB
        public async Task<ActionResult<Question>> CreateQuestion(
            [FromForm] string questionText,
            IFormFile? image)
        {
            string? savedFile = null;

            if (image != null && image.Length > 0)
            {
                var ext = Path.GetExtension(image.FileName);
                var timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                savedFile = $"{timestamp}{ext}";
                var path = Path.Combine(_uploadPath, savedFile);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }
            }

            var question = new Question
            {
                QuestionText = questionText,
                ImagePath = savedFile
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetQuestion), new { id = question.Id }, question);
        }

        // PUT: api/questions/5
        [HttpPut("{id}")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UpdateQuestion(int id, [FromForm] string questionText, IFormFile? image)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
                return NotFound();

            question.QuestionText = questionText;

            if (image != null && image.Length > 0)
            {
                if (!string.IsNullOrEmpty(question.ImagePath))
                {
                    var old = Path.Combine(_uploadPath, question.ImagePath);
                    if (System.IO.File.Exists(old))
                        System.IO.File.Delete(old);
                }

                var ext = Path.GetExtension(image.FileName);
                var timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                var newName = $"{timestamp}{ext}";
                var newPath = Path.Combine(_uploadPath, newName);

                using (var stream = new FileStream(newPath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                question.ImagePath = newName;
            }

            _context.Entry(question).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(question);
        }

        // DELETE: api/questions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question == null)
                return NotFound();

            if (!string.IsNullOrEmpty(question.ImagePath))
            {
                var path = Path.Combine(_uploadPath, question.ImagePath);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
