namespace OrderFlow.Domain.Entities;

public sealed class ProductoPresentacion
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId => Producto.EmpresaId;
    public Producto Producto { get; }
    public UnidadMedida UnidadMedida { get; }
    public string Nombre { get; }
    public decimal PrecioGeneral { get; private set; }

    public ProductoPresentacion(Producto producto, UnidadMedida unidadMedida, string nombre, decimal precioGeneral)
    {
        ArgumentNullException.ThrowIfNull(producto);
        ArgumentNullException.ThrowIfNull(unidadMedida);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);

        if (producto.EmpresaId != unidadMedida.EmpresaId)
        {
            throw new ArgumentException("La unidad y el producto deben pertenecer a la misma empresa.", nameof(unidadMedida));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(precioGeneral);

        Producto = producto;
        UnidadMedida = unidadMedida;
        Nombre = nombre.Trim();
        PrecioGeneral = precioGeneral;
    }

    public void CambiarPrecioGeneral(decimal precioGeneral)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(precioGeneral);
        PrecioGeneral = precioGeneral;
    }
}
