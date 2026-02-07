using System.Collections.ObjectModel;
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

        [HttpPost]

        public async Task<IActionResult> AddSkinCollection(SkinCollection skinCollection)
        {
            try
            {
                _context.SkinCollections.Add(skinCollection);
                await _context.SaveChangesAsync();
                return CreatedAtRoute ("GetSkinCollection", new{id = skinCollection.Id}, skinCollection);


            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]

        public async Task<IActionResult> GetSkinCollection(
            [FromQuery] string? name
        )
        {
            try
            {
                var query = _context.SkinCollections
                .AsNoTracking()
                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    name = name.Trim();

                    query = query.Where(s => EF.Functions.Like(s.Name, $"%{name}%"));
                }

                var skinCollection = await query
                .ToListAsync();
                
                return Ok(skinCollection);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
            
        }

        [HttpGet("{id:int}", Name = "GetSkinCollection")]

        public async Task<IActionResult> GetSkinCollection(int id)
        {
            try
            {
                var skinCollection = await _context.SkinCollections.FindAsync(id);

                if(skinCollection is null)
                {
                    return NotFound();
                }
                return Ok(skinCollection);

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPut("{id:int}")]

        public async Task<IActionResult> UpdateSkinCollection(int id, [FromBody]SkinCollection skinCollection)
        {
            try
            {
                if(id != skinCollection.Id)
                {
                    return BadRequest("id mismatch with url");
                }
                if(!await _context.SkinCollections.AnyAsync(p => p.Id == id))
                {
                    return NotFound();
                }
                _context.SkinCollections.Update(skinCollection);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete("{id:int}")]

        public async Task<IActionResult> DeleteSkinCollection(int id)
        {
            try
            {
                var skinCollection = await _context.SkinCollections.FindAsync(id);
                if (skinCollection is null)
                {
                    return NotFound();
                }
                _context.SkinCollections.Remove(skinCollection);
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
