namespace ApiObligatorio.Interfaces;

public interface ITransaccionCampania : IAsyncDisposable
{
    Task ConfirmarAsync(CancellationToken cancellationToken);
}

