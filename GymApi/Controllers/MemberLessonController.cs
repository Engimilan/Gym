using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }
        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] MemberLessonDTO dto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == dto.MemberId);
                var lesson = await _context.Lessons.FindAsync(dto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Nemjo azonosito" });
                }

                var assigned = member.Lessons.FirstOrDefault(l => l.Id == dto.LessonId);

                if (assigned is null)
                {
                    return StatusCode(409, new { message = "Nincs ilyen osszerendeles" });
                }

                member.Lessons.Remove(assigned);
                await _context.SaveChangesAsync();

                return StatusCode(200, new
                {
                    message = "Torolve",
                    result = new { MemberId = member.Id, LessonId = lesson.Id }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members.Include(m => m.Lessons).ToListAsync();
                return StatusCode(200, new { message = "Jo", result = members });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == id);

                if (member is null)
                {
                    return StatusCode(404, new { message = "Nemjo" });
                }

                return StatusCode(200, new { message = "Jo", result = member });
            }
            catch (Exception exception)
            {
                return StatusCode(400, new { message = exception.Message });
            }
        }
    }

}
