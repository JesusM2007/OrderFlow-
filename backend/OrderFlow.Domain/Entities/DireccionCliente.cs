namespace OrderFlow.Domain.Entities;

public sealed class DireccionCliente
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public Guid ClienteId { get; }
    public string Direccion { get; }

    public DireccionCliente(Cliente cliente, string direccion)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        ArgumentException.ThrowIfNullOrWhiteSpace(direccion);

        EmpresaId = cliente.EmpresaId;
        ClienteId = cliente.Id;
        Direccion = direccion.Trim();
    }
}
