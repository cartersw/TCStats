using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkinController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SkinController(AppDbContext context)
        {
            _context = context;
        }
        


    }
}
