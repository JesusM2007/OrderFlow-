namespace OrderFlow.Domain.Entities;

public sealed class UnidadMedida
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public string Nombre { get; }
    public bool PermiteDecimales { get; }

    public UnidadMedida(Empresa empresa, string nombre, bool permiteDecimales)
    {
        ArgumentNullException.ThrowIfNull(empresa);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);

        EmpresaId = empresa.Id;
        Nombre = nombre.Trim();
        PermiteDecimales = permiteDecimales;
    }
}
