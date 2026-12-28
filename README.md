# Diseño de Maristas Mediterránea

Manual de marca y catálogo de componentes para el Portal y las demás aplicaciones de Maristas Mediterránea.

- **Verlo:** <https://danielsg-maristasmediterranea.github.io/maristas-diseno/>
- **Las reglas:** [AGENTS.md](AGENTS.md), para personas y para agentes de IA.
- **Qué se puede reutilizar:** el código, sí; el logo y las imágenes, solo en trabajos para Maristas. Está en [LICENSE.md](LICENSE.md).

## Arrancar el catálogo

Necesitas el SDK de .NET 10.

```bash
dotnet run --project catalogo
```

Ábrelo en <http://localhost:5210>.

Cada cambio que llega a `main` se publica solo en la web (`.github/workflows/publicar.yml`).

## Usar el tema en otra aplicación

Copia la carpeta `catalogo/wwwroot/tema` dentro del `wwwroot` (o la carpeta pública) de tu aplicación. No edites la copia: los cambios se hacen en este repositorio.

### Con Radzen

Radzen.Blazor 9.0.5 y su tema gratuito `material-base`. Carga los ficheros en este orden:

```html
<link rel="stylesheet" href="_content/Radzen.Blazor/css/material-base.css" />
<link rel="stylesheet" href="tema/maristas-marca.css" />
<link rel="stylesheet" href="tema/maristas-radzen.css" />
<link rel="stylesheet" href="tema/maristas-patrones.css" />
```

Copia también `catalogo/TextosRadzen.cs`, que pone en español los textos propios de Radzen, cambia su `namespace` y regístralo en `Program.cs`:

```csharp
builder.Services.AddScoped<IComponentActivator, TextosRadzen>();
```

Si la aplicación usa `<RadzenTheme>`, quítalo: carga el tema por su cuenta y puede quedar después del nuestro.

### Sin Radzen

Carga `maristas-marca.css` y usa sus variables. `maristas-patrones.css` es opcional: da la cabecera, los paneles y la lectura de datos de las pantallas de gestión.

```html
<link rel="stylesheet" href="tema/maristas-marca.css" />
<style>
    body { background: var(--mm-fondo); color: var(--mm-texto); font: var(--mm-cuerpo)/var(--mm-cuerpo-interlineado) var(--mm-letra); }
    h1 { color: var(--mm-titulo); font-size: var(--mm-titulo-1); font-weight: var(--mm-titulo-peso); line-height: var(--mm-titulo-interlineado); }
    .boton { border: 0; border-radius: var(--mm-radio-pildora); padding: .75rem 1.25rem; background: var(--mm-azul); color: #fff; font: 700 1rem var(--mm-letra); }
</style>
```

Para una web pública, añade `data-variante="publica"` a la etiqueta `html`.

La letra, Plus Jakarta Sans, va dentro de la carpeta `tema`: no se pide nada a Google. Su licencia (SIL Open Font) permite usarla y distribuirla; conserva `letra/OFL.txt` al copiarla.

## Cambiar el lema cada curso

Sustituye el contenido de `catalogo/wwwroot/tema/lema`: las imágenes, con fondo transparente, y `lema.json`, con el texto, el curso, el enlace y el sublema y la pieza de cada mes. Los meses que no estén en la lista muestran solo el lema. Sin `lema.json`, la portada no muestra la franja.
