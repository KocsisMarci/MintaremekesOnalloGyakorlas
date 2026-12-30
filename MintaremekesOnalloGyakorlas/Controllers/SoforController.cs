using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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

    }
}
