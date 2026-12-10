using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonController(GymdbContext context) 
        {
            _context=context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDTO newlesson)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = newlesson.Name,
                    Trainer = newlesson.Trainer,
                    DurationMinutes = newlesson.DurationMinutes,
                    Level = newlesson.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Hozzadadva", result = lesson });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return StatusCode(404, new { message = "Sikertelen" });
                }
                else
                {
                    return StatusCode(200, new { message = "Siker", result = lessons });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson is null)
                {
                    return StatusCode(404, new { message = "Nemjo" });
                }
                else
                {
                    return StatusCode(200, new { message = "Jo", result = lesson });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }


    }
}
