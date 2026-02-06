using System.Reflection.Metadata.Ecma335;
using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RarityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RarityController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]

        public async Task<IActionResult> AddRarity(Rarity rarity)
        {
            try
            {
                _context.Rarities.Add(rarity);
                await _context.SaveChangesAsync();
                return CreatedAtRoute ("GetRarity", new{id = rarity.Id}, rarity);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]

        public async Task<IActionResult> GetRarity(
            [FromQuery] string? name
        )
        {
            try
            {
                var query = _context.Rarities
                .AsNoTracking()
                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    name = name.Trim();

                    query = query.Where(s => EF.Functions.Like(s.Name, $"%{name}%"));
                }
                var rarity = await query
                .ToListAsync();
                return Ok(rarity);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
            
        }

        [HttpGet("{id:int}", Name = "GetRarity")]

        public async Task<IActionResult> GetRarity(int id)
        {
            try
            {
                var rarity = await _context.Rarities.FindAsync(id);

                if(rarity is null)
                {
                    return NotFound();
                }
                return Ok(rarity);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut("{id:int}")]

        public async Task<IActionResult> UpdateRarity(int id, [FromBody] Rarity rarity)
        {
            try
            {
                if(id != rarity.Id)
                {
                    return BadRequest("id mismatch body url");
                }
                if(!await _context.Rarities.AnyAsync(p => p.Id == id))
                {
                    return NotFound();
                }
                _context.Rarities.Update(rarity);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete("{id:int}")]

        public async Task<IActionResult> DeleteRarity(int id)
        {
            try
            {
                var rarity = await _context.Rarities.FindAsync(id);
                if(rarity is null)
                {
                    return NotFound();
                }
                _context.Rarities.Remove(rarity);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


        


    }
}
