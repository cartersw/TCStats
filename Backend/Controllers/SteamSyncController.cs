using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/admin/steam")]
    [ApiController]
    public class SteamSyncController : ControllerBase
    {
        
        private readonly AppDbContext _context;

        public SteamSyncController(AppDbContext context)
        {
            _context = context;
        }
    }
}
