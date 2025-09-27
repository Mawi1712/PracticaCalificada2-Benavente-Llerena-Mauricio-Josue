using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;

namespace PortalInmobiliario.Controllers
{
    [Authorize]
    public class VisitasController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public VisitasController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Agendar(int inmuebleId, DateTime fechaInicio, DateTime fechaFin, string? notas)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (fechaInicio >= fechaFin) ModelState.AddModelError("", "Fecha inicio debe ser menor a fecha fin.");
            if (fechaInicio.TimeOfDay < TimeSpan.FromHours(8) || fechaFin.TimeOfDay > TimeSpan.FromHours(19))
                ModelState.AddModelError("", "Las visitas solo pueden agendarse entre 08:00 y 19:00.");

            if (!ModelState.IsValid)
            {
                TempData["VisitaError"] = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            var overlap = await _db.Visitas.AnyAsync(v => v.InmuebleId == inmuebleId && v.Estado != EstadoVisita.Cancelada &&
                v.FechaInicio < fechaFin && fechaInicio < v.FechaFin);
            if (overlap)
            {
                TempData["VisitaError"] = "Existe otra visita solapada en ese intervalo.";
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            var visita = new Visita
            {
                InmuebleId = inmuebleId,
                UsuarioId = user.Id,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Notas = notas
            };
            _db.Visitas.Add(visita);
            await _db.SaveChangesAsync();
            TempData["VisitaOk"] = "Visita solicitada correctamente.";
            return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
        }

        [HttpPost]
        public async Task<IActionResult> Reservar(int inmuebleId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var now = DateTime.UtcNow;
            var exists = await _db.Reservas.AnyAsync(r => r.InmuebleId == inmuebleId && r.FechaExpiracion > now);
            if (exists)
            {
                TempData["ReservaError"] = "El inmueble ya tiene una reserva activa.";
                return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
            }

            var reserva = new Reserva
            {
                InmuebleId = inmuebleId,
                UsuarioId = user.Id,
                FechaCreacion = DateTime.UtcNow,
                FechaExpiracion = DateTime.UtcNow.AddHours(48)
            };
            _db.Reservas.Add(reserva);
            await _db.SaveChangesAsync();
            TempData["ReservaOk"] = "Reserva creada por 48 horas.";
            return RedirectToAction("Details", "Catalogo", new { id = inmuebleId });
        }
    }
}
