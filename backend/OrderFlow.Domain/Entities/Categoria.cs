namespace OrderFlow.Domain.Entities;

public sealed class Categoria
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid EmpresaId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private Categoria()
    {
    }

    public Categoria(Guid empresaId, string nombre)
    {
        if (empresaId == Guid.Empty)
        {
            throw new ArgumentException("El Id de la empresa es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la categoría es obligatorio");
        }
        EmpresaId = empresaId;
        Nombre = nombre.Trim();
    }

    public void CambiarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la categoría es obligatorio");
        }
        Nombre = nombre.Trim();
    }

    public void Desactivar()
    {
        Activo = false;
    }

    public void Activar()
    {
        Activo = true;
    }   
}
