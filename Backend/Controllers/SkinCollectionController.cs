using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkinCollectionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SkinCollectionController(AppDbContext context)
        {
            _context = context;
        }
    }
}
