# Diseño de Maristas Mediterránea

Reglas de interfaz para el Portal y para cualquier aplicación nueva, la haga quien la haga. Este fichero es la única fuente: si otro documento dice algo distinto, manda este.

## Dónde está cada cosa

| Qué | Dónde |
|---|---|
| Colores, letra, espacios, esquinas y sombras | `catalogo/wwwroot/tema/maristas-marca.css` |
| Tema para Radzen.Blazor 9.0.5 | `catalogo/wwwroot/tema/maristas-radzen.css` |
| Patrones de página (clases `mm-`) | `catalogo/wwwroot/tema/maristas-patrones.css` |
| Logos | `catalogo/wwwroot/tema/logos/` |
| Lema del curso (texto, enlace y piezas) | `catalogo/wwwroot/tema/lema/` |
| Letra y su licencia | `catalogo/wwwroot/tema/letra/` |
| Código de cada ejemplo | `catalogo/Ejemplos/*.razor` |
| Cuándo usar cada componente y cuándo no | `catalogo/Pages/Componentes/*.razor` |
| Portada modelo, con el lema | `catalogo/Pages/Modelos/Portada.razor` |
| Página de listado modelo | `catalogo/Pages/Modelos/ListadoEquipos.razor` |
| Página de ficha modelo | `catalogo/Pages/Modelos/FichaEquipo.razor` |

Cómo instalar el tema en otra aplicación: `README.md`.

## Antes de escribir una pantalla

1. Si es un listado o una ficha, parte de la página modelo.
2. Para cada componente, abre su página y su ejemplo. No inventes parámetros de Radzen: compruébalos en los ejemplos o en la documentación de la versión 9.0.5.
3. Si no hay página modelo que sirva, mira cómo resuelven esa pantalla productos conocidos antes de inventar.
4. Si falta algo, propón añadirlo aquí en vez de resolverlo solo en tu aplicación.

## Marca

- **Dos variantes.** Gestión, la de partida: compacta, para tablas y formularios. Web pública (`<html data-variante="publica">`): títulos grandes y mucho aire. Mismos colores y misma letra.
- **Usa variables**, nunca colores ni medidas de marca escritos a mano. En pantallas Radzen valen también las `--rz-*`, que ya apuntan a las de marca.
- **Azul** (`--mm-azul`): acción principal, enlaces y elemento activo.
- **Magenta** (`--mm-magenta`): acento. En la web pública puede ser la llamada principal; en gestión, solo detalles.
- **Rosa** (`--mm-rosa`): solo decoración, nunca texto.
- **Texto secundario:** `--mm-texto-secundario` solo sobre blanco. Sobre fondos suaves, y siempre en gestión, `--mm-texto-secundario-fuerte`.
- **Contraste mínimo:** 4,5 en texto normal; 3 en texto grande, iconos y bordes de campos.
- **Logo:** sobre blanco o fondo muy claro. No lo redibujes, deformes ni recolorees.
- El verde de WhatsApp es solo para WhatsApp.

## Textos

- De tú, con frases cortas y palabras de uso diario: «Subir archivos», no «¡Vamos allá!».
- Sin eslóganes, saludos ni descripciones que repitan el título, la etiqueta o el botón. Los textos de ayuda, solo si evitan un error o explican una consecuencia.
- **Nada en mayúsculas**: ni `text-transform: uppercase` ni `.ToUpper()` al pintar. Los datos se muestran como están guardados.
- Botones con el verbo de la tarea: «Guardar cambios», no «Aceptar».
- Los errores dicen qué ha pasado y qué hacer. Sin códigos ni mensajes técnicos.
- Fechas `dd/MM/yyyy`, con barras. Dato vacío: «—».
- Los textos propios de Radzen vienen en inglés: los traduce `catalogo/TextosRadzen.cs`, que se copia y registra en cada aplicación. Los de los diálogos (`OkButtonText`, `CancelButtonText`) se ponen al abrirlos.

## Estructura de una página de gestión

- La ruta (`RadzenBreadCrumb`) va encima del título y a la izquierda, con los mismos nombres que el menú. En móvil basta con el nivel anterior: «‹ Equipos».
- **Un solo `h1`**, igual que la entrada del menú. No lo repitas dentro de la tarjeta.
- Título a la izquierda y acciones a la derecha. En móvil el alta sigue visible y el resto pasa a un menú «⋯».
- El contenido va en un `RadzenCard class="mm-panel"`: borde fino, sin sombra. Sin tarjetas dentro de tarjetas.
- Mientras carga, el título y los filtros ya se ven. Lo demás es un solo esqueleto (`mm-esqueleto`, con `RadzenSkeleton`) con la forma y el alto de lo que llega; de ahí, directo a los datos o al vacío.
- Nada se mueve al cargar: las imágenes llevan `width` y `height`, o un hueco con alto fijo.
- **Nunca una ventana sobre otra.** Resuélvelo todo en la misma. Única excepción: la confirmación de borrado, y mejor si se borra desde la ficha.
- Sin rayas de color a la izquierda de tarjetas, listas o avisos.
- **Etiquetas de estado solo para excepciones**: averiado, vencido, retrasado. El estado normal va en texto.
- Sin métricas de adorno ni el mismo dato dos veces. Antes de quitar un filtro o un dato que ya existe, pregunta a quien usa la pantalla.
- Los errores y la falta de permisos van en un `RadzenAlert`.
- Pie al final del contenido, no fijo.

### Listados

- A la vista, el buscador y los dos filtros más usados. El resto, bajo «Más filtros».
- Los filtros aplicados que quedan ocultos en «Más filtros» salen como etiquetas que se pueden quitar. Los que están a la vista no se repiten.
- Un solo sistema de filtros: no los combines con `AllowFiltering` de la tabla.
- El recuento va junto a las acciones del listado y no se repite en el paginador.
- Toda la fila abre el registro (`RowClick` y `mm-tabla-enlace`) y el identificador es un enlace, para el teclado y para abrir en otra pestaña. Sin columna «Ver».
- Tabla con `Density.Compact` e identificador en negrita en la primera columna.
- **Un dato por columna**, con su cabecera. No juntes dos datos en una («Tipo / Ámbito»). Debajo del identificador solo va lo que lo describe o lo que no necesita columna.
- **Sin desplazamiento horizontal**, tampoco dentro de la tabla. Si no caben todas, las columnas menos importantes se ocultan y su dato baja debajo del identificador: primero `mm-col-amplia`, después `mm-col-media`. Nunca se pierde un dato.
- Decide con quien usa la pantalla qué columnas bajan al final: son las que sirven para distinguir las filas.
- Única excepción: tablas para comparar cifras (presupuestos, meses, cuadrantes). Ahí sí hay desplazamiento dentro de la tabla, con la primera columna fija (`Frozen`).
- Si se ordena por un dato que no siempre tiene columna, pon «Ordenar por» encima de la tabla.
- Sin siglas que no entienda todo el mundo: «Resultados clave», no «KRs».
- Si no hay filas, explica por qué y ofrece la salida.

### Fichas

- **Lectura sin campos desactivados.** En consulta, pares etiqueta-valor (`dl.mm-lectura`). Los campos aparecen solo al pulsar «Editar».
- Cabecera con ruta, identificador, estado si es una excepción, «Volver al listado» (que conserva los filtros) y «Editar» si hay permiso.
- Pestañas en una sola línea, que se desplaza si no caben.

### Portada y lema del curso

- El lema va solo en la portada, con `FranjaLema`: el sublema y la pieza del mes cambian solos. Nunca en listados, fichas ni formularios.
- Es texto con nuestra letra, no una imagen. Los colores del cartel se quedan dentro de las piezas: botones y enlaces siguen en azul.
- Las piezas de madera, a partir de 4,5rem. Más pequeño, los dibujos sueltos de `lema/dibujos`. El corazón morado del lema no sustituye al logo.
- Sin animaciones ni ventanas de bienvenida.
- Sin lema, la portada tiene que verse bien igual.

## Botones

| Acción | Presentación |
|---|---|
| Alta, en la cabecera | `Primary`, `Small`, icono `add` |
| Otras acciones de la página | `Primary`, `Variant.Outlined`, `Small` |
| Acciones del listado | `Primary`, `Variant.Text`, `Small` |
| Acción propia de una fila (abrirla no lleva botón) | `Primary`, `Variant.Text`, `Small`, con `aria-label` que nombre el registro |
| Guardar un formulario | `Primary`, «Guardar cambios», icono `save`, bloqueado mientras guarda |
| Cancelar o volver | `Base`, `Variant.Outlined` |
| Borrar | `Danger`, con confirmación que nombre el registro |

- **No uses `ButtonStyle.Secondary`**: es magenta y compite con el azul.
- Un solo botón relleno por zona.

## Código

- Componentes Radzen reales, sin sustitutos propios. Nada de Bootstrap (`card shadow mb-4`) ni Syncfusion.
- Campos en `RadzenFormField Variant="Variant.Outlined"`, con `Component` igual al `Name` del control.
- Buscador con `AllowFloatingLabel="false"`: si no, la etiqueta tapa el texto de ayuda.
- Para buscar mientras se escribe, `Immediate="true"`. Nunca `@bind-Value:event="oninput"`: en Radzen 9 rompe la página.
- Ancho del menú con `--rz-sidebar-width`, no con `Style` en `RadzenSidebar`: en línea rompe el menú en móvil. Ponle `class="mm-menu"`.
- El estilo propio de una pantalla va en su `.razor.css`; para llegar al interior de un componente Radzen, `::deep` desde un contenedor HTML propio.
- Para adaptarte al ancho usa `@container` (`.mm-pagina` ya es contenedor), no el ancho de la ventana.
- En ASP.NET Core, los `<link>` y `<script>` propios llevan `asp-append-version="true"`, para que el navegador no use una copia antigua.
- Todo icono sin texto lleva `aria-label`. El foco del teclado se tiene que ver.

## Antes de darlo por bueno

- Repasada otra vez para quitar: textos, datos, etiquetas y botones que no hacen falta.
- Compila sin errores ni avisos nuevos.
- Mirado en el navegador a 320, 390, 650 y 1.050 px, sin desplazamiento horizontal de la página.
- Probado con teclado, y con los estados de carga, vacío y error.
- Contraste comprobado si has usado una pareja de colores nueva.

## Cambios en este repositorio

- Un color o medida se cambia solo en `maristas-marca.css`; el catálogo lo lee de ahí.
- El código que enseña el catálogo es el propio fichero de `Ejemplos/`: no lo copies en otro sitio.
- Componente nuevo: ejemplo en `Ejemplos/`, página en `Pages/Componentes/` y entrada en `Datos/PaginasComponentes.cs`.
- Radzen está fijado a 9.0.5. Si se sube de versión, revisa `maristas-radzen.css` y todo el catálogo.
- Este repositorio es público, y también su historial: solo datos inventados, sin nombres reales, correos, secretos ni direcciones internas.

## Diferencias con las reglas anteriores del Portal

Estas reglas salen de la skill `radzen-components` del Portal. Cambia el color, no la forma de trabajar:

| Antes (Material) | Ahora |
|---|---|
| Morado `#4340D2` como principal | Azul `--mm-azul` |
| Rosa `#e31c65` en enlaces y ruta | Enlaces y ruta en azul; magenta solo como acento |
| Roboto | Plus Jakarta Sans |
| Esquinas de 4 px (tarjetas, 12 px) | 10 px; tarjetas, 16 px; botones en píldora |
