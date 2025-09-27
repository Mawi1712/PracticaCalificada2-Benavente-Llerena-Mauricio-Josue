using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public InmueblesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index() => View(await _db.Inmuebles.ToListAsync());

        public IActionResult Create() => View(new Inmueble());

        [HttpPost]
        public async Task<IActionResult> Create(Inmueble model)
        {
            if (!ModelState.IsValid) return View(model);
            _db.Inmuebles.Add(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _db.Inmuebles.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Inmueble model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            _db.Inmuebles.Update(model);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleActivo(int id)
        {
            var item = await _db.Inmuebles.FindAsync(id);
            if (item == null) return NotFound();
            item.Activo = !item.Activo;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> AgendaHoy()
        {
            var hoy = DateTime.UtcNow.Date;
            var visitas = await _db.Visitas.Include(v => v.Inmueble)
                .Where(v => v.FechaInicio.Date == hoy)
                .OrderBy(v => v.FechaInicio)
                .ToListAsync();
            return View(visitas);
        }

        [HttpPost]
        public async Task<IActionResult> Confirmar(int id)
        {
            var v = await _db.Visitas.FindAsync(id);
            if (v == null) return NotFound();
            v.Estado = EstadoVisita.Confirmada;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(AgendaHoy));
        }

        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            var v = await _db.Visitas.FindAsync(id);
            if (v == null) return NotFound();
            v.Estado = EstadoVisita.Cancelada;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(AgendaHoy));
        }

        public async Task<IActionResult> ReservasActivas()
        {
            var now = DateTime.UtcNow;
            var reservas = await _db.Reservas.Include(r => r.Inmueble).Where(r => r.FechaExpiracion > now).ToListAsync();
            return View(reservas);
        }

        [HttpPost]
        public async Task<IActionResult> LiberarReserva(int id)
        {
            var r = await _db.Reservas.FindAsync(id);
            if (r == null) return NotFound();
            _db.Reservas.Remove(r);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(ReservasActivas));
        }
    }
}
