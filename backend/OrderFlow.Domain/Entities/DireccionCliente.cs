namespace OrderFlow.Domain.Entities;

public class DireccionCliente
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid EmpresaId { get; private set; }
    public Guid ClienteId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Direccion { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private DireccionCliente()
    {
    }

    public DireccionCliente(
        Guid empresaId,
        Guid clienteId,
        string nombre,
        string direccion)
    {
        if (empresaId == Guid.Empty)
        {
            throw new ArgumentException("El Id de la empresa es obligatorio");
        }

        if (clienteId == Guid.Empty)
        {
            throw new ArgumentException("El Id del cliente es obligatorio");
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre es obligatorio");
        }

        if (string.IsNullOrWhiteSpace(direccion))
        {
            throw new ArgumentException("La dirección es obligatoria");
        }

        EmpresaId = empresaId;
        ClienteId = clienteId;
        Nombre = nombre.Trim();
        Direccion = direccion.Trim();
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