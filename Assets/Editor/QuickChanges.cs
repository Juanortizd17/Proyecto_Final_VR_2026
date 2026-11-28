using UnityEditor;
using UnityEngine;

namespace MixLab.EditorTools
{
    /// <summary>
    /// Menú "Tools › Laboratorio de Mezclas › Cambiar…": abre directo el archivo (y la línea) donde se cambia
    /// cada cosa que se suele pedir. Así no hay que buscar en el proyecto durante la clase.
    /// Después de cambiar contenido (ingredientes, bebidas, reacciones, clientes, letreros):
    /// Tools › Mix Lab › Build Scene.
    /// </summary>
    public static class QuickChanges
    {
        const string Menu = "Tools/Laboratorio de Mezclas/Cambiar/";

        [MenuItem(Menu + "Números del juego (tiempo, puntos, eventos)", priority = 0)]
        static void Settings()
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameSettings>("Assets/Resources/" + GameSettings.ResourceName + ".asset");
            if (asset == null) { Debug.LogWarning("Falta AjustesDelJuego: usa Tools › Mix Lab › Build Scene"); return; }
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }

        [MenuItem(Menu + "Ingredientes", priority = 20)] static void Ingredients() => Open("Assets/Editor/ContenidoDelJuego.cs", "CreateIngredients()");
        [MenuItem(Menu + "Bebidas (recetas)", priority = 21)] static void Recipes() => Open("Assets/Editor/ContenidoDelJuego.cs", "CreateRecipes(");
        [MenuItem(Menu + "Reacciones (textos, puntos, colores)", priority = 22)] static void Reactions() => Open("Assets/Editor/ContenidoDelJuego.cs", "CreateReactions()");
        [MenuItem(Menu + "Reglas químicas (qué reacción ocurre)", priority = 23)] static void Rules() => Open("Assets/Scripts/MixLab/Comun/Core/ReactionRules.cs", "public static ReactionId Evaluate");
        [MenuItem(Menu + "Orden del estante", priority = 24)] static void Shelf() => Open("Assets/Editor/MixSceneBuilder.cs", "LeftShelf =");

        [MenuItem(Menu + "Clientes (nombres, ropa, peinados)", priority = 40)] static void Customers() => Open("Assets/Scripts/MixLab/Comun/Customer/Customer.cs", "Looks =");
        [MenuItem(Menu + "Público y mesas", priority = 41)] static void Crowd() => Open("Assets/Editor/MixSceneBuilder.Crowd.cs", "static void BuildPatrons");

        [MenuItem(Menu + "Textos del entrenamiento", priority = 60)] static void Tutorial() => Open("Assets/Scripts/MixLab/Comun/UI/MixTutorial.cs", "DesktopSteps =");
        [MenuItem(Menu + "Textos del menú inicial", priority = 61)] static void MenuTexts() => Open("Assets/Editor/MixSceneBuilder.Boards.cs", "static void BuildMainMenu");
        [MenuItem(Menu + "Frases de cierre del turno", priority = 62)] static void Feedback() => Open("Assets/Scripts/MixLab/Comun/UI/MixBoard.cs", "string Feedback()");
        [MenuItem(Menu + "Avisos de eventos (hora pico, apagón)", priority = 63)] static void Events() => Open("Assets/Scripts/MixLab/Comun/Core/MixGameManager.cs", "IEnumerator EventLoop");
        [MenuItem(Menu + "Letreros de neón del bar", priority = 64)] static void Signs() => Open("Assets/Editor/MixSceneBuilder.Ambience.cs", "Sign_MixLab");

        [MenuItem(Menu + "Controles VR (verter, agitar, palancas)", priority = 80)] static void Vr() => Open("Assets/Scripts/MixLab/VR/VrPourable.cs", "pourAngle");
        [MenuItem(Menu + "Movimiento en PC", priority = 81)] static void Pc() => Open("Assets/Scripts/MixLab/PC/DesktopPlayer.cs", "walkSpeed");
        [MenuItem(Menu + "Calidad gráfica", priority = 82)] static void Quality() => Open("Assets/Scripts/MixLab/Comun/Ambience/QualityGovernor.cs", "crowdPerTier =");
        [MenuItem(Menu + "Carpeta de canciones", priority = 83)]
        static void Songs() => EditorUtility.RevealInFinder("Assets/StreamingAssets/Musica/House");

        /// <summary>Abre el script en el editor de código, en la primera línea que contiene el texto.</summary>
        static void Open(string path, string find)
        {
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            if (script == null) { Debug.LogWarning("No se encontró " + path); return; }
            int line = 1;
            var lines = System.IO.File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++) if (lines[i].Contains(find)) { line = i + 1; break; }
            AssetDatabase.OpenAsset(script, line);
        }
    }
}
