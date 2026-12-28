namespace Catalogo.Datos;

public class Equipo
{
    public int Id { get; set; }
    public string Codigo { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Tipo { get; set; } = "";
    public string Centro { get; set; } = "";
    public string? Ubicacion { get; set; }
    public string Estado { get; set; } = "";
    public string? NumeroSerie { get; set; }
    public DateTime? FechaCompra { get; set; }
    public decimal? Precio { get; set; }
    public DateTime? ProximaRevision { get; set; }
    public bool AvisarRevision { get; set; }
    public string? Observaciones { get; set; }

    public Equipo Copia() => (Equipo)MemberwiseClone();
}

/// <summary>Datos inventados. Las fechas de revisión se mueven con el día de hoy para que siempre haya vencidas y próximas.</summary>
public static class EquiposDemo
{
    public static readonly string[] Tipos = ["Portátil", "Tableta", "Proyector", "Impresora"];
    public static readonly string[] Centros = ["Centro Norte", "Centro Sur", "Centro Este"];
    public static readonly string[] Estados = ["En uso", "En préstamo", "Averiado", "De baja"];

    private static readonly string[] Nombres = ["Portátil de 14 pulgadas", "Tableta de 10 pulgadas", "Proyector de aula", "Impresora láser"];
    private static readonly string[] Ubicaciones = ["Aula 1", "Aula 2", "Biblioteca", "Secretaría", "Sala de profesores"];

    public static readonly List<Equipo> Todos = [.. Enumerable.Range(1, 48).Select(Crear)];

    private static Equipo Crear(int n) => new()
    {
        Id = n,
        Codigo = $"EQ-{n:0000}",
        Nombre = Nombres[(n - 1) % 4],
        Tipo = Tipos[(n - 1) % 4],
        Centro = Centros[n % 3],
        Ubicacion = n % 7 == 0 ? null : Ubicaciones[n % 5],
        Estado = n % 11 == 0 ? "De baja" : n % 8 == 0 ? "Averiado" : n % 5 == 0 ? "En préstamo" : "En uso",
        NumeroSerie = n % 6 == 0 ? null : $"DEMO-{n * 731:00000}",
        FechaCompra = new DateTime(2023, 9, 1).AddDays(n * 19),
        Precio = 180 + n * 13.5m,
        ProximaRevision = n % 9 == 0 ? null : DateTime.Today.AddDays(n * 11 % 200 - 20),
        AvisarRevision = n % 2 == 1,
        Observaciones = n % 4 == 1 ? "Se entrega con funda y cargador." : null,
    };
}

public static class EstadosVista
{
    public static Radzen.BadgeStyle Estilo(string estado) => estado switch
    {
        "En uso" => Radzen.BadgeStyle.Success,
        "En préstamo" => Radzen.BadgeStyle.Info,
        "Averiado" => Radzen.BadgeStyle.Danger,
        _ => Radzen.BadgeStyle.Light,
    };
}
