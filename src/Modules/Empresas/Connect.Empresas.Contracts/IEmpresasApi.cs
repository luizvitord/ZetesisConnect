namespace Connect.Empresas.Contracts;

public interface IEmpresasApi
{
    Task<bool> PodeAcessarAsync(Guid usuarioId, Guid empresaId, CancellationToken ct = default);
}
