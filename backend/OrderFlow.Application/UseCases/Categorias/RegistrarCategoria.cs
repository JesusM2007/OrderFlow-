using System.ComponentModel.DataAnnotations;
using OrderFlow.Application.Contracts;
using OrderFlow.Application.DTOs.Categorias;
using OrderFlow.Domain.Entities;

namespace OrderFlow.Application.UseCases.Categorias;

public sealed class RegistrarCategoria(IRegistroCategorias registro)
{
    // El identificador debe provenir del contexto autorizado, fuera del DTO.
    public async Task<CategoriaDto?> EjecutarAsync(
        Guid empresaAutorizadaId,
        RegistrarCategoriaSolicitud solicitud,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(solicitud);
        if (empresaAutorizadaId == Guid.Empty)
        {
            throw new ArgumentException("Se requiere una empresa autorizada.", nameof(empresaAutorizadaId));
        }

        cancellationToken.ThrowIfCancellationRequested();
        Validator.ValidateObject(solicitud, new ValidationContext(solicitud), validateAllProperties: true);

        var empresa = await registro.BuscarEmpresaAsync(empresaAutorizadaId, cancellationToken);
        if (empresa is null || empresa.Id != empresaAutorizadaId)
        {
            return null;
        }

        var categoria = new Categoria(empresa, solicitud.Nombre);
        await registro.GuardarCategoriaAsync(categoria, cancellationToken);

        return new CategoriaDto(categoria.Id, categoria.Nombre);
    }
}
