using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        [HttpGet]

        public async Task<IActionResult> GetSkinCollection()
        {
            try
            {
                var skincollection = await _context.SkinCollections.ToListAsync();
                return Ok(skincollection);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
            
        }
    }
}
