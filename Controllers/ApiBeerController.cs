using ASP_Net.Models;
using ASP_Net.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_Net.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBeerController : ControllerBase
    {
        private readonly PubContext _context;
        public ApiBeerController (PubContext context){
            _context = context;
        }

        public async Task<List<BeerBrandViewModel>> Get()
        {
            return await _context.Beers.Include(b=>b.Brand)
                .Select(b=> new BeerBrandViewModel
                {
                    Name = b.Name,
                    Brand = b.Brand.Name
                })
                .ToListAsync();
        }
    }
}
