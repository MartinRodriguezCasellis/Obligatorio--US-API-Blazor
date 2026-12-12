using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Exceptions;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
namespace ApiObligatorio.Repositories;
public sealed class AuditoriaRepository(SigaDbContext db) : IAuditoriaRepository
{
    public async Task RegistrarAsync(Auditoria auditoria, CancellationToken ct)
    {
        db.Auditorias.Add(auditoria);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException e) when (e.InnerException is MySqlException { Number: 1062 or 1205 or 1213 })
        { throw new ConflictoPersistenciaAccesoException(e); }
    }
}

