using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IS345Store.Data;

namespace IS345Store.Controllers
{
    // API used by the Users Search page (cascading lists):
    // returns the names of all users that have the selected role.
    [Route("api/[controller]")]
    [ApiController]
    public class getnameAPIController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public getnameAPIController(ApplicationContext context)
        {
            _context = context;
        }

        // GET: api/getnameAPI/customer   or   api/getnameAPI/admin
        [HttpGet("{role}")]
        public async Task<ActionResult<List<string>>> get(string role)
        {
            // only a logged-in admin can read the names
            if (HttpContext.Session.GetString("Role") != "admin")
            {
                return Unauthorized();
            }

            var names = await _context.usersaccounts
                .Where(u => u.role == role)
                .OrderBy(u => u.name)
                .Select(u => u.name ?? "")
                .ToListAsync();

            return names;
        }
    }
}
