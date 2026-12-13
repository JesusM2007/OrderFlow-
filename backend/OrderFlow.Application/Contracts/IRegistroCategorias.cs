using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.Contracts;

public interface IRegistroCategorias
{
    Task<Empresa?> BuscarEmpresaAsync(Guid empresaId, CancellationToken cancellationToken);

    Task GuardarCategoriaAsync(Categoria categoria, CancellationToken cancellationToken);
}
