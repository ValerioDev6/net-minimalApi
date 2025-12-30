using System.ComponentModel.DataAnnotations;

namespace MinimalApi.Basic.Domain.Dtos;

public record ProductDto(
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
        string Name,
    string Description,
    string SKU,
    decimal Price,
    DateTime StartDate,
    DateTime EndDate
);
