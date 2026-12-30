using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Console;
using MintaremekesOnalloGyakorlas.Models;
using System.Linq.Expressions;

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


        /*
         POST: api/Sofor
Új sofőr adatait rögzíti. A Sofor objektumot a kérés törzsében kapja.
Üres Sofor objektumra 400-as válasz és “Hiányzó adatok” üzenetet küldjön.
Sikeres rögzítés esetén 200-as státuszkóddal és “Sikeres rögzítés” üzenettel tér vissza.
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel tér vissza.
        */

        [HttpPost("PostSofor")]

        public async Task<IActionResult> PostSofor(Sofor sofor)
        {
            try
            {
                if (sofor is null)
                {
                    return BadRequest("Hiányzó adatok");
                }

                else
                {
                    _context.ChangeTracker.Clear();

                    await _context.Sofors.AddAsync(sofor);

                    await _context.SaveChangesAsync();

                    return Ok("Sikeres rögzités");

                }
            }

            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }


        /*
PUT: api/Sofor/id
Meglévő sofőr adatait módosítja. A Sofor objektumot a kérés törzsében kapja. Az azonosítót külön is megkapja a kérésben.
Ha a kapott id és a Sofor id eltérő, akkor 400-as válasz és “Eltérő azonosító” üzenetet küldjön.
Ha nincs megfelelő azonosítójú Sofor objektum, akkor 404 státuszkóddal és “Hiányzó azonosító id” üzenettel térjen vissza, ahol az id helyen a keresett azonosító szerepel.
Sikeres módosítás esetén 200-as státuszkóddal és “Sikeres módosítás” üzenettel tér vissza.
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel tér vissza.

         */



        [HttpPut("PutSoforById")]

        public IActionResult PutSofor(Sofor sofor, int id)
        {
            try
            {
                if (sofor.Id != id){
                    return BadRequest("Eltérő azonosító");
                }

                else
                {
                    var adottSofor = _context.Sofors.AsNoTracking().FirstOrDefault(sof => sof.Id == id);

                    if (adottSofor is null) {
                        return NotFound($"Hiányzó azonosító {id}");
                    }

                    _context.Update(sofor);

                    _context.SaveChanges();

                    return Ok("Sikeres módosítás");


                }

            }

            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
            
            }

        /*
         DELETE: api/Sofor/id
Adott azonosítójú sofőr adatait törli, az id a keresett sofőr azonosítója
Sikeres törlés esetén 200-as státuszkóddal és “Sikeres törlés” üzenettel tér vissza.
Ha nincs ilyen sofőr, akkor 404-es státuszkóddal és “Hiányzó azonosító id” üzenettel térjen vissza, ami a keresett id-t tartalmazza.
Hiba esetén 500-as státuszkóddal és a hiba okára utaló üzenettel tér vissza.

       */


        [HttpDelete]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                 _context.ChangeTracker.Clear();

                var keresett=await _context.Sofors.FirstOrDefaultAsync(sofor => sofor.Id==id);
                if (keresett is null) {
                    return NotFound($"Hiányzó azonosító {id}");
                }

                _context.Remove(keresett);

                await _context.SaveChangesAsync();

                return Ok("Sikeres törlés");
            }

            catch (Exception ex) {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
