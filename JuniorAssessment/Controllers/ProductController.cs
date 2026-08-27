using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JuniorAssessment.Data;
using Microsoft.EntityFrameworkCore;

namespace JuniorAssessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController (AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products
                                   .Include(x => x.Category)
                                   .ToListAsync();
            return Ok(products);

        }
    }
}
