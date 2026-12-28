namespace Catalogo.Datos;

public record PaginaCatalogo(string Texto, string Ruta, string Icono, string Resumen);

/// <summary>Índice único: lo usan el menú lateral y la portada.</summary>
public static class PaginasComponentes
{
    public static readonly PaginaCatalogo[] Todas =
    [
        new("Botones", "componentes/botones", "smart_button", "Acciones, jerarquía y estados"),
        new("Campos de formulario", "componentes/campos", "edit_note", "Texto, número, validación y buscador"),
        new("Desplegable", "componentes/desplegable", "arrow_drop_down_circle", "Elegir una o varias opciones"),
        new("Fecha", "componentes/fecha", "calendar_month", "Siempre en formato dd/MM/yyyy"),
        new("Casillas e interruptor", "componentes/casillas", "check_box", "Casilla, opciones e interruptor"),
        new("Tarjeta", "componentes/tarjeta", "crop_landscape", "Agrupar contenido relacionado"),
        new("Tabla de datos", "componentes/tabla", "table", "Listados que se ordenan y paginan"),
        new("Etiquetas de estado", "componentes/etiquetas", "label", "Solo para lo que se sale de lo normal"),
        new("Alertas", "componentes/alertas", "info", "Avisos, errores y confirmaciones"),
        new("Pestañas", "componentes/pestanas", "tab", "Partes de una misma ficha"),
        new("Ruta de navegación", "componentes/ruta", "chevron_right", "Dónde está la página"),
        new("Carga y vacío", "componentes/estados", "hourglass_empty", "Mientras llega y cuando no hay datos"),
    ];
}
