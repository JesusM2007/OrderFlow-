namespace OrderFlow.Domain.Entities;

public sealed class PrecioCliente
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public Guid ClienteId { get; }
    public Guid ProductoPresentacionId { get; }
    public decimal Precio { get; }

    public PrecioCliente(Cliente cliente, ProductoPresentacion presentacion, decimal precio)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        ArgumentNullException.ThrowIfNull(presentacion);
        ArgumentOutOfRangeException.ThrowIfNegative(precio);

        if (cliente.EmpresaId != presentacion.EmpresaId)
        {
            throw new ArgumentException("El cliente y la presentación deben pertenecer a la misma empresa.", nameof(presentacion));
        }

        EmpresaId = cliente.EmpresaId;
        ClienteId = cliente.Id;
        ProductoPresentacionId = presentacion.Id;
        Precio = precio;
    }
}
