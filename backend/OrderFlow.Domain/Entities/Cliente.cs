namespace OrderFlow.Domain.Entities;

public sealed class Cliente
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public string RazonSocial { get; }
    public string Identificacion { get; }
    public bool Activo { get; private set; } = true;

    public Cliente(Empresa empresa, string razonSocial, string identificacion)
    {
        ArgumentNullException.ThrowIfNull(empresa);
        ArgumentException.ThrowIfNullOrWhiteSpace(razonSocial);
        ArgumentException.ThrowIfNullOrWhiteSpace(identificacion);

        EmpresaId = empresa.Id;
        RazonSocial = razonSocial.Trim();
        Identificacion = identificacion.Trim();
    }

    public void Desactivar() => Activo = false;
}
