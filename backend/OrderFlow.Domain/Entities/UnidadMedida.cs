namespace OrderFlow.Domain.Entities;

public sealed class UnidadMedida
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid EmpresaId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Abreviatura { get; private set; } = string.Empty;
    public bool PermiteDecimales { get; private set; }
    public bool Activo { get; private set; } = true;

    private UnidadMedida()
    {
    }

    public UnidadMedida(Guid empresaId, string nombre, string abreviatura, bool permiteDecimales)
    {
        if (empresaId == Guid.Empty)
        {
            throw new ArgumentException("El Id de la empresa es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre de la unidad de medida es obligatorio");
        }
        if (string.IsNullOrWhiteSpace(abreviatura))
        {
            throw new ArgumentException("La abreviatura es obligatoria");
        }
        EmpresaId = empresaId;
        Nombre = nombre.Trim();
        Abreviatura = abreviatura.Trim();
        PermiteDecimales = permiteDecimales;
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
