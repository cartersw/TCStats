using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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


        public async Task<IActionResult> AddSkin(Skin skin)
        {
            try
            {
                _context.Skins.Add(skin);
                await _context.SaveChangesAsync();
                return CreatedAtRoute("GetSkin", new{id = skin.Id}, skin);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]

        public async Task<IActionResult> GetSkin()
        {
            try
            {
                var skin = await _context.Skins.ToListAsync();
                return Ok(skin);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);

            }
        }
        

        [HttpGet("{id:int}", Name ="GetSkin")]

        public async Task<IActionResult> GetSkin(int id)
        {
            try
            {
                var skin = await _context.Skins
                .Include(s => s.SkinCollection)
                .Include(s => s.Rarity)
                .FirstOrDefaultAsync(s => s.Id == id);

                if(skin is null)
                {
                    return NotFound();
                }
                return Ok(skin);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }




    }
}
