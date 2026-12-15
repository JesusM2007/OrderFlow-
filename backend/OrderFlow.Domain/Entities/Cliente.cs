namespace OrderFlow.Domain.Entities;

public sealed class Cliente
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid EmpresaId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Identificacion { get; private set; } = string.Empty;
    public string Correo { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private Cliente()
    {
    }

    public Cliente(Guid empresaId, string nombre, string identificacion, string correo, string telefono)
    {
        if (empresaId == Guid.Empty)
        {
            throw new ArgumentException("El Id de la empresa es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del cliente es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(identificacion))
        {
            throw new ArgumentException("La identificación del cliente es obligatoria");
        }
        EmpresaId = empresaId;
        Nombre = nombre.Trim();
        Identificacion = identificacion.Trim();
        Correo = correo.Trim();
        Telefono = telefono.Trim();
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
