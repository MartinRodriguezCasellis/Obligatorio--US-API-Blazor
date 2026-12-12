using ApiObligatorio.DTOs.Auth;
using ApiObligatorio.Models;
namespace ApiObligatorio.Interfaces;
public interface ITokenService { LoginRespuestaDto Crear(Usuario usuario); }

