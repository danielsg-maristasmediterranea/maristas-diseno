using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using Radzen.Blazor;

namespace Catalogo;

/// <summary>
/// Pone en español los textos que Radzen trae por defecto en inglés, incluidos los que solo oye un lector de pantalla.
/// Se registra una vez: builder.Services.AddScoped&lt;IComponentActivator, TextosRadzen&gt;();
/// Si una página da su propio texto, manda el de la página. No incluye los de AllowFiltering, que no usamos en las tablas.
/// </summary>
public class TextosRadzen(IServiceProvider servicios) : IComponentActivator
{
    private static readonly Dictionary<string, string> Textos = new()
    {
        ["EmptyText"] = "No hay datos.",
        ["PagingSummaryFormat"] = "Página {0} de {1} · {2} en total",
        ["PageSizeText"] = "por página",
        ["NavigationAriaLabel"] = "Páginas",
        ["FirstPageTitle"] = "Primera página",
        ["FirstPageAriaLabel"] = "Ir a la primera página",
        ["PrevPageTitle"] = "Página anterior",
        ["PrevPageAriaLabel"] = "Ir a la página anterior",
        ["NextPageTitle"] = "Página siguiente",
        ["NextPageAriaLabel"] = "Ir a la página siguiente",
        ["LastPageTitle"] = "Última página",
        ["LastPageAriaLabel"] = "Ir a la última página",
        ["PageTitleFormat"] = "Página {0}",
        ["PageAriaLabelFormat"] = "Ir a la página {0}",
        ["ClearAriaLabel"] = "Quitar selección",
        ["SearchAriaLabel"] = "Buscar",
        ["SearchTextPlaceholder"] = "Buscar…",
        ["EmptyAriaLabel"] = "Sin selección",
        ["RemoveChipTitle"] = "Quitar",
        ["SelectedItemsText"] = "seleccionados",
        ["OpenAriaLabel"] = "Abrir opciones",
        ["PrevMonthAriaLabel"] = "Mes anterior",
        ["NextMonthAriaLabel"] = "Mes siguiente",
        ["PopupAriaLabel"] = "Calendario",
        ["HourAriaLabel"] = "Hora",
        ["MinutesAriaLabel"] = "Minutos",
        ["SecondsAriaLabel"] = "Segundos",
        ["OkAriaLabel"] = "Aceptar hora",
        ["UpAriaLabel"] = "Subir",
        ["DownAriaLabel"] = "Bajar",
        ["CloseSideDialogAriaLabel"] = "Cerrar panel",
        ["ChooseText"] = "Elegir fichero",
        ["DeleteText"] = "Borrar",
        ["NextText"] = "Siguiente",
        ["PreviousText"] = "Anterior",
        ["NextTitle"] = "Ir al paso siguiente",
        ["PreviousTitle"] = "Ir al paso anterior",
        ["ToggleAriaLabel"] = "Abrir o cerrar",
    };

    private readonly Dictionary<Type, List<(PropertyInfo Propiedad, string Texto)>> _porTipo = [];

    public IComponent CreateInstance([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type componentType)
    {
        var componente = (IComponent)ActivatorUtilities.CreateInstance(servicios, componentType);
        if (componentType.Assembly != typeof(RadzenButton).Assembly) return componente;

        if (!_porTipo.TryGetValue(componentType, out var cambios))
        {
            _porTipo[componentType] = cambios = [.. componentType.GetProperties()
                .Where(p => p.PropertyType == typeof(string) && p.CanWrite && Textos.ContainsKey(p.Name))
                .Select(p => (p, Textos[p.Name]))];
        }
        foreach (var (propiedad, texto) in cambios) propiedad.SetValue(componente, texto);
        return componente;
    }
}
