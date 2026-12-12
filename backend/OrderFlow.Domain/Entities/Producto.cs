namespace OrderFlow.Domain.Entities;

public sealed class Producto
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid EmpresaId { get; }
    public Guid CategoriaId { get; }
    public string Codigo { get; }
    public string Nombre { get; }
    public bool Activo { get; private set; } = true;

    public Producto(Categoria categoria, string codigo, string nombre)
    {
        ArgumentNullException.ThrowIfNull(categoria);
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        ArgumentException.ThrowIfNullOrWhiteSpace(nombre);

        EmpresaId = categoria.EmpresaId;
        CategoriaId = categoria.Id;
        Codigo = codigo.Trim();
        Nombre = nombre.Trim();
    }

    public void Desactivar() => Activo = false;
}
