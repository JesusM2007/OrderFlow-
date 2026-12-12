namespace OrderFlow.Domain.Entities;

public sealed class DetallePedido
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public Guid PedidoId { get; }
    public Guid ProductoPresentacionId { get; }
    public decimal CantidadSolicitada { get; }
    public decimal PrecioUnitario { get; }
    public decimal Importe => CantidadSolicitada * PrecioUnitario;

    internal DetallePedido(Pedido pedido, ProductoPresentacion presentacion, decimal cantidadSolicitada, decimal precioUnitario)
    {
        EmpresaId = pedido.EmpresaId;
        PedidoId = pedido.Id;
        ProductoPresentacionId = presentacion.Id;
        CantidadSolicitada = cantidadSolicitada;
        PrecioUnitario = precioUnitario;
    }
}
