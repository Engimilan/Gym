using GymApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonController(GymdbContext context) 
        {
            context=_context;
        }
    }
}
