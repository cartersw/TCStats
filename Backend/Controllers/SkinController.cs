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

        public async Task<IActionResult> GetSkins(
            [FromQuery] int? rarityId,
            [FromQuery] int? skinCollectionId,
            [FromQuery] string? name
            )
        {
            try
            {
                var query = _context.Skins
                .AsNoTracking()
                .AsQueryable();
                

                if (rarityId.HasValue)
                {
                    query = query.Where(s => s.RarityId == rarityId.Value);
                }

                if (skinCollectionId.HasValue)
                {
                    query = query.Where(s => s.SkinCollectionId == skinCollectionId.Value);
                }

                if (!string.IsNullOrWhiteSpace(name))
                {
                    name = name.Trim();

                    query = query.Where(s => EF.Functions.Like(s.Name, $"%{name}%"));
                }

                var skins = await query
                .Include(s => s.Rarity)
                .Include(s => s.SkinCollection)
                .ToListAsync();
                
                return Ok(skins);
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

       
        [HttpPut("{id:int}")]

        public async Task<IActionResult> UpdateSkin(int id, [FromBody] Skin skin)
        {
            try
            {
                if(id != skin.Id)
                {
                    return BadRequest("id mismatch body url");
                }
                if(!await _context.Skins.AnyAsync(p => p.Id == id))
                {
                    return NotFound();
                }
                _context.Skins.Update(skin);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        
        



    }
}
