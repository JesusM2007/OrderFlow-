using OrderFlow.Domain.Enums;

namespace OrderFlow.Domain.Entities;

public sealed class Pedido
{
    private readonly List<DetallePedido> _detalles = [];

    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public Guid ClienteId { get; }
    public Guid DireccionClienteId { get; }
    public string DireccionEntrega { get; }
    public DateOnly FechaEntrega { get; }
    public string? Observaciones { get; }
    public EstadoPedido Estado { get; } = EstadoPedido.Pendiente;
    public IReadOnlyList<DetallePedido> Detalles { get; }
    public decimal Subtotal => _detalles.Sum(detalle => detalle.Importe);

    public Pedido(Cliente cliente, DireccionCliente direccion, DateOnly fechaEntrega, string? observaciones = null)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        ArgumentNullException.ThrowIfNull(direccion);

        if (!cliente.Activo)
        {
            throw new InvalidOperationException("Un cliente inactivo no puede registrar pedidos.");
        }

        if (direccion.EmpresaId != cliente.EmpresaId || direccion.ClienteId != cliente.Id)
        {
            throw new ArgumentException("La dirección debe pertenecer al cliente del pedido.", nameof(direccion));
        }

        if (fechaEntrega == default)
        {
            throw new ArgumentException("El pedido debe tener una fecha de entrega.", nameof(fechaEntrega));
        }

        EmpresaId = cliente.EmpresaId;
        ClienteId = cliente.Id;
        DireccionClienteId = direccion.Id;
        DireccionEntrega = direccion.Direccion;
        FechaEntrega = fechaEntrega;
        Observaciones = observaciones?.Trim();
        Detalles = _detalles.AsReadOnly();
    }

    public void AgregarDetalle(ProductoPresentacion presentacion, decimal cantidad, PrecioCliente? precioCliente = null)
    {
        ArgumentNullException.ThrowIfNull(presentacion);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cantidad);

        if (presentacion.EmpresaId != EmpresaId)
        {
            throw new ArgumentException("La presentación debe pertenecer a la empresa del pedido.", nameof(presentacion));
        }

        if (!presentacion.Producto.Activo)
        {
            throw new InvalidOperationException("Un producto inactivo no puede agregarse al pedido.");
        }

        if (!presentacion.UnidadMedida.PermiteDecimales && cantidad != decimal.Truncate(cantidad))
        {
            throw new ArgumentException("La unidad de medida requiere una cantidad entera.", nameof(cantidad));
        }

        if (precioCliente is not null &&
            (precioCliente.EmpresaId != EmpresaId || precioCliente.ClienteId != ClienteId ||
             precioCliente.ProductoPresentacionId != presentacion.Id))
        {
            throw new ArgumentException("El precio personalizado debe corresponder al cliente y la presentación.", nameof(precioCliente));
        }

        var precioUnitario = precioCliente?.Precio ?? presentacion.PrecioGeneral;
        _detalles.Add(new DetallePedido(this, presentacion, cantidad, precioUnitario));
    }
}
