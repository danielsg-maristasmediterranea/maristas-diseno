namespace Catalogo.Datos;

/// <summary>Filtros del listado modelo. Vive fuera de la página para conservarlos al volver de la ficha.</summary>
public class FiltrosEquipos
{
    public string? Texto { get; set; }
    public string? Estado { get; set; } = "En uso";
    public string? Tipo { get; set; }
    public string? Centro { get; set; }
    public DateTime? RevisionAntesDe { get; set; }
}
