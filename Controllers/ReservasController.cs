using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalInmobiliario.Data;
using PortalInmobiliario.Models;
using PortalInmobiliario.Data.Services;

public class VisitaService
{
    private readonly ApplicationDbContext _ctx;

    public VisitaService(ApplicationDbContext ctx) => _ctx = ctx;

    public async Task<(bool ok, string? error, Visita? visita)> SolicitarVisitaAsync(int inmuebleId, string userId, DateTime inicio, DateTime fin)
    {
        if (inicio >= fin) return (false, "Fecha inicio debe ser anterior a fecha fin.", null);

        await using var trx = await _ctx.Database.BeginTransactionAsync();

        bool overlap = await _ctx.Visitas
            .Where(v => v.InmuebleId == inmuebleId && v.Estado != VisitaEstado.Cancelada)
            .AnyAsync(v => v.FechaInicio < fin && v.FechaFin > inicio);

        if (overlap)
        {
            await trx.RollbackAsync();
            return (false, "Ya existe una visita solapada para este inmueble.", null);
        }

        var visita = new Visita
        {
            InmuebleId = inmuebleId,
            UsuarioId = userId,
            FechaInicio = inicio,
            FechaFin = fin,
            Estado = VisitaEstado.Solicitada
        };

        _ctx.Visitas.Add(visita);
        await _ctx.SaveChangesAsync();
        await trx.CommitAsync();

        return (true, null, visita);
    }
}
