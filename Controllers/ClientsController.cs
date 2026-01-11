using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProiectSeminarMP.Data;
using ProiectSeminarMP.Models;

namespace ProiectSeminarMP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ProiectSeminarMPContext _context;

        public ClientsController(ProiectSeminarMPContext context)
        {
            _context = context;
        }

        // GET api/Clients/lookup?email=Client1@gmail.com
        [HttpGet("lookup")]
        public async Task<ActionResult<Client>> GetClientByEmail([FromQuery] string email)
        {
            var client = await _context.Client.FirstOrDefaultAsync(c => c.Email == email);

            if (client == null)
            {
                return NotFound(); 
            }

            return client; // RETURN CLIENT ID & EMAIL
        }
    }
}