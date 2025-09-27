using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using System.Text.Json;

namespace PortalInmobiliario.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IDistributedCache _cache;
        private readonly ILogger<CatalogoController> _logger;
        private const int PageSize = 6;

        public CatalogoController(ApplicationDbContext db, IDistributedCache cache, ILogger<CatalogoController> logger)
        {
            _db = db;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string? ciudad, TipoInmueble? tipo, decimal? precioMin, decimal? precioMax, int? dormitorios, int page = 1)
        {
            // server-side validation
            if (precioMin < 0 || precioMax < 0 || dormitorios < 0)
            {
                ModelState.AddModelError("", "Parametros numericos no pueden ser negativos.");
            }
            if (precioMin.HasValue && precioMax.HasValue && precioMin > precioMax)
            {
                ModelState.AddModelError("", "Precio minimo no puede ser mayor al maximo.");
            }

            // Save last filters in session
            HttpContext.Session.SetString("Filtros_Ciudad", ciudad ?? "");
            HttpContext.Session.SetString("Filtros_Tipo", tipo?.ToString() ?? "");
            HttpContext.Session.SetString("Filtros_PrecioMin", precioMin?.ToString() ?? "");
            HttpContext.Session.SetString("Filtros_PrecioMax", precioMax?.ToString() ?? "");
            HttpContext.Session.SetString("Filtros_Dormitorios", dormitorios?.ToString() ?? "");

            // Cache key
            var cacheKey = $"inmuebles:{ciudad}:{tipo}:{precioMin}:{precioMax}:{dormitorios}:{page}";
            var cached = await _cache.GetStringAsync(cacheKey);
            List<Inmueble>? items = null;
            if (!string.IsNullOrEmpty(cached))
            {
                try { items = JsonSerializer.Deserialize<List<Inmueble>>(cached); }
                catch { items = null; }
            }
            if (items == null)
            {
                var query = _db.Inmuebles.AsNoTracking().Where(i => i.Activo);
                if (!string.IsNullOrEmpty(ciudad)) query = query.Where(i => i.Ciudad == ciudad);
                if (tipo.HasValue) query = query.Where(i => i.Tipo == tipo.Value);
                if (precioMin.HasValue) query = query.Where(i => i.Precio >= precioMin.Value);
                if (precioMax.HasValue) query = query.Where(i => i.Precio <= precioMax.Value);
                if (dormitorios.HasValue) query = query.Where(i => i.Dormitorios >= dormitorios.Value);

                items = await query.OrderBy(i => i.Id).Skip((page-1)*PageSize).Take(PageSize).ToListAsync();
                // cache
                var opts = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60) };
                await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(items), opts);
            }

            ViewBag.Page = page;
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var inmueble = await _db.Inmuebles.FirstOrDefaultAsync(i => i.Id == id && i.Activo);
            if (inmueble == null) return NotFound();

            HttpContext.Session.SetString("UltimoInmuebleId", inmueble.Id.ToString());
            HttpContext.Session.SetString($"UltimoInmuebleTitulo", inmueble.Titulo);

            return View(inmueble);
        }
    }
}
