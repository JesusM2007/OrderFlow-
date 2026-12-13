using System.ComponentModel.DataAnnotations;

namespace OrderFlow.Application.DTOs.Categorias;

public sealed record RegistrarCategoriaSolicitud(
    [property: Required(ErrorMessage = "El nombre de la categoría es obligatorio.")] string Nombre);
