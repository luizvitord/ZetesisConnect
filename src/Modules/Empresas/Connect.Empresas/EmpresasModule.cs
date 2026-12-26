using Connect.Empresas.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Connect.Empresas;

public static class EmpresasModule
{
    public static IServiceCollection AddEmpresas(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<IEmpresasApi, EmpresasApi>();
        return services;
    }

    public static IEndpointRouteBuilder MapEmpresas(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/empresas").WithTags("Empresas");
        grupo.MapGet("/ping", () => Results.Ok("Empresas no ar"));
        return app;
    }
}

internal sealed class EmpresasApi : IEmpresasApi
{
    public Task<bool> PodeAcessarAsync(Guid usuarioId, Guid empresaId, CancellationToken ct = default)
        => Task.FromResult(false);
}