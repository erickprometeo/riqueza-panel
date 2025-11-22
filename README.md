# Simulador de Evolución Humana (Unity)

Plantilla inicial para el simulador con un gestor de tiempo, datos de tribus y UI básica.

## Estructura de carpetas
- `Assets/Scripts/Simulation/Tribe.cs`: clase serializable con atributos y lógica de tick para cada tribu.
- `Assets/Scripts/Managers/GameManager.cs`: controla la velocidad de la simulación y ejecuta los ticks.
- `Assets/Scripts/Managers/TribeManager.cs`: crea las tres tribus iniciales y notifica cambios a la UI.
- `Assets/Scripts/Simulation/ClimateSystem.cs`: calcula biomas, temperatura global y eventos climáticos, ajustando las tasas de natalidad/mortalidad de cada tribu por tick.
- `Assets/Scripts/UI/TribeListUI.cs`: muestra la información de las tribus en un elemento `Text`.
- `Assets/Scripts/UI/ClimateUI.cs`: muestra temperatura global y el bioma dominante.

## Pasos para usar en Unity (copiar y pegar)
1. Crea o abre un proyecto 3D/2D en Unity y copia la carpeta `Assets` dentro de tu proyecto. Los scripts no dependen de paquetes externos, así que funcionan al pegarse tal cual.
2. En la escena principal, crea un GameObject vacío llamado `GameManager` y agrega los componentes:
   - `GameManager` (script)
   - `TribeManager` (script)
   - `ClimateSystem` (script)
3. UI mínima rápida:
   - Crea un Canvas (Screen Space - Overlay) y dentro un `Text` (UI > Text) llamado `TribeInfoText`.
   - Ajusta la fuente a monoespaciada si quieres columnas alineadas.
   - Agrega el script `TribeListUI` al Canvas (o a otro GameObject de UI) y arrastra el `Text` al campo `Tribe Info Text` en el inspector.
   - Si usas el sistema UI clásico, asegúrate de tener un `EventSystem` en la escena (Unity lo crea automáticamente al añadir el primer elemento UI).
   - (Opcional) Añade otro `Text` llamado `ClimateText` para mostrar información climática y adjunta el script `ClimateUI` en el Canvas.
4. Referencias entre scripts:
   - En el `GameManager`, asigna el componente `TribeManager` en el campo `Tribe Manager` (drag & drop desde el mismo GameObject).
   - En el `GameManager`, asigna el componente `ClimateSystem` en el campo `Climate System`.
   - (Opcional) Asigna un `ClimateUI` en el `GameManager` y arrástrale el `Text` creado en el campo `Climate Text`.
   - En el `TribeManager`, asigna el componente `TribeListUI` en el campo `Tribe List UI`.
5. Controles de velocidad opcionales: crea tres botones (UI > Button) y vincula sus `OnClick()` a los métodos públicos del `GameManager`:
   - `GameManager.SetSpeedPaused`
   - `GameManager.SetSpeedNormal`
   - `GameManager.SetSpeedFast`
6. Pulsa Play: la simulación hará ticks cada `secondsPerTick` segundos, avanzando `yearsPerTick` años por tick y actualizando las estadísticas en pantalla. Puedes modificar los valores en el inspector sin tocar código.

## Notas
- Los valores iniciales de las tribus Omu, Naru y Sira están precargados con rasgos diferenciados.
- El sistema es extensible: añade más comportamientos en `Tribe.SimulateTick` o nuevos managers para clima, guerra y mutaciones.
