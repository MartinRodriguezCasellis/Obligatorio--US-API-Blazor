using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;
public interface IAuditoriaRepository { Task RegistrarAsync(Auditoria auditoria, CancellationToken ct); }

