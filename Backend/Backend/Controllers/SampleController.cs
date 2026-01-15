
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SampleController : ControllerBase
{
    private readonly AppDbContext _context;

    public SampleController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]

    public async Task<IActionResult> AddSample(Sample sample)
    {
        try
        {
            _context.Samples.Add(sample);
            await _context.SaveChangesAsync();
            return CreatedAtRoute("GetSample", new{id = sample.Id}, sample); // 200 ok status code + person object in the body
        }
        catch (Exception ex){
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error message in body
            
        }
        
    }

    [HttpGet]

    public async Task<IActionResult> GetSample()
    {
        try
        {
            var sample = await _context.Samples.ToListAsync();
            return Ok(sample); // 200 ok status code + person object in the body
        }
        catch (Exception ex){
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error message in body
            
        }
        
    }

    [HttpGet("{id:int}", Name ="GetSample")]

    public async Task<IActionResult> GetSample(int id)
    {
        try
        {
            var sample = await _context.Samples.FindAsync(id);

            if(sample is null)
            {
                return NotFound();
            }
            return Ok(sample); // 200 ok status code + person object in the body
        }
        catch (Exception ex){
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error message in body
            
        }
        
    }

    [HttpPut("{id:int}")]

    public async Task<IActionResult> UpdateSample(int id, [FromBody]Sample sample)
    {
        try
        {
            if(id != sample.Id)
            {
                return BadRequest("id in url and body mismatch");
            }
            if(!await _context.Samples.AnyAsync(p => p.Id == id))
            {
                return NotFound();
            }
            _context.Samples.Update(sample);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex){
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error message in body
            
        }
        
    }

    [HttpDelete("{id:int}")]

    public async Task<IActionResult> DeleteSample(int id)
    {
        try
        {
            
            var sample = await _context.Samples.FindAsync(id);

            if(sample is null)
            {
                return NotFound();
            }
            _context.Samples.Remove(sample);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex){
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message); // 500 internal server error message in body
            
        }
        
    }

   
}

