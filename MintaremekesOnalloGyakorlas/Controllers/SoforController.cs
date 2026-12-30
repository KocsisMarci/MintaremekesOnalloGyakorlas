using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MintaremekesOnalloGyakorlas.Models;

namespace MintaremekesOnalloGyakorlas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoforController : ControllerBase
    {

        private FlottaContext _context;
        public SoforController(FlottaContext context) {
            _context = context;
        }

        /*
         GET: api/Sofor
A sofőrök adatait adja vissza egy listában 200-as státuszkóddal
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel tér vissza.
GET: api/Sofor/id
Adott azonosítójú sofőr adatait adja vissza, az id a keresett sofőr azonosítója
Ha nincs ilyen sofőr, akkor 404-es státuszkóddal és “Hiányzó azonosító id” üzenettel térjen vissza, ami a keresett id-t tartalmazza.
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel tér vissza.

         */

        [HttpGet]

        public IActionResult GetAll() {
            try
            {
                var soforok = _context.Sofors.ToList();
                return Ok(soforok);

            }
            
            catch (Exception ex) {
                return StatusCode(500, $"{ex.Message}");
            }
        }


        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var sofor = await _context.Sofors.FirstOrDefaultAsync(sofor => sofor.Id == id);

                if(sofor is null){
                    return NotFound($"Hányzó azonositó {id}");
                }

                else
                {
                    return Ok(sofor);

                }
            }

            catch (Exception ex) {
                return StatusCode(500, $"{ex.Message}");
            
            }
        }
    }
}
