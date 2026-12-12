namespace OrderFlow.Domain.Entities;

public sealed class Empresa
{
    public Guid Id { get; } = Guid.NewGuid();
    public string NombreComercial { get; }
    public string Identificacion { get; }

    public Empresa(string nombreComercial, string identificacion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreComercial);
        ArgumentException.ThrowIfNullOrWhiteSpace(identificacion);

        NombreComercial = nombreComercial.Trim();
        Identificacion = identificacion.Trim();
    }
}
