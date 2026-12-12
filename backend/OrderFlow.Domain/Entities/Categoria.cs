namespace OrderFlow.Domain.Entities;

public sealed class Categoria
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public string Nombre { get; }

    public Categoria(Empresa empresa, string nombre)
    {
        ArgumentNullException.ThrowIfNull(empresa);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);

        EmpresaId = empresa.Id;
        Nombre = nombre.Trim();
    }
}
