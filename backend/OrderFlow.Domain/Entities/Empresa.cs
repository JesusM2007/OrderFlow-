namespace OrderFlow.Domain.Entities;

public sealed class Empresa
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Nombre { get; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private Empresa()
    {
    }

    public Empresa(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        { 
            throw new ArgumentException("El nombre de la empresa es obligatorio"); 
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
