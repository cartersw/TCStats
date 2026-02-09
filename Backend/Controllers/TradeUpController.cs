using Backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TradeUpController : ControllerBase
    {
        
        private readonly AppDbContext _context;

        public TradeUpController(AppDbContext context)
        {
            _context = context;
        }
        
    }
}
