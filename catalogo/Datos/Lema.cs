namespace Catalogo.Datos;

public record MesLema(int Mes, string Sublema, string Pieza);

/// <summary>Lema del curso. Se lee de tema/lema/lema.json: cada septiembre se cambia esa carpeta, no el código.</summary>
public record Lema(string Curso, string Texto, string TextoConSublema, string Enlace, string Pieza, MesLema[] Meses)
{
    /// <summary>Null en julio y agosto, que no tienen sublema.</summary>
    public MesLema? DelMes(int mes) => Array.Find(Meses, m => m.Mes == mes);

    /// <summary>La pieza del mes, que se ve grande, y las de los dos meses anteriores del curso.</summary>
    public IEnumerable<string> Piezas(int mes)
    {
        var i = Array.FindIndex(Meses, m => m.Mes == mes);
        var anteriores = (i < 0 ? Meses : Meses[..i]).Reverse().Take(2).Select(m => m.Pieza);
        return anteriores.Prepend(i < 0 ? Pieza : Meses[i].Pieza);
    }
}
