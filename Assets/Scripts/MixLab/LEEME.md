# Scripts del Laboratorio de Mezclas

Juego de realidad virtual para Meta Quest (Unity + XR Interaction Toolkit).

| Carpeta | Qué contiene |
|---|---|
| `Core/` | `ReactionRules` (la química), `MixGameManager` (el turno), `MixSaveRepository` (JSON y CSV), `PerfProbe` (rendimiento) |
| `Data/` | `IngredientData`, `RecipeData`, `ReactionData`, `MixEnums`, `GameSettings` (números del juego) |
| `Interaction/` | La estación y las manos: `MixGlass`, `Bottle`, `MixAnalyzer`, `TemperatureLever`, `ShakeLever`, `VrPourable` (verter inclinando), `VrGlass` (agitar y vaciar), `VrLever` (palancas), `CoasterSocket` (posavasos) |
| `Player/` | `PlayerRig`: el jugador (XR Origin), lo coloca en el puesto de la barra |
| `Customer/` | `Customer`, `Patron` |
| `UI/` | `MainMenu`, `MixBoard`, `ReactionBookBoard`, `MixTutorial`, `HistoryBoard`, `JukeboxBoard` |
| `Ambience/` | `MusicPlayer`, `DiscoLights`, `Dancer`, `QualityGovernor` |
