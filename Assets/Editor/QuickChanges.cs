using System.IO;
using UnityEditor;
using UnityEngine;

namespace MixLab.EditorTools
{
    /// <summary>
    /// Menú "Tools › Laboratorio de Mezclas › Cambiar…": abre dentro de Unity la parte exacta del código
    /// donde se cambia cada cosa. Se edita el texto y se pulsa Guardar; Unity recompila solo.
    /// Después de cambiar contenido (ingredientes, bebidas, reacciones, letreros, estante): Tools › Mix Lab › Build Scene.
    /// </summary>
    public class QuickChanges : EditorWindow
    {
        const string Menu = "Tools/Laboratorio de Mezclas/Cambiar/";

        string path, heading, hint;
        int firstLine, lastLine;          // líneas (base 0) del fragmento que se muestra
        string text, original;
        Vector2 scroll;
        string status = "";

        [MenuItem(Menu + "Números del juego (tiempo, puntos, eventos)", priority = 0)]
        static void Settings()
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameSettings>("Assets/Resources/" + GameSettings.ResourceName + ".asset");
            if (asset == null) { Debug.LogWarning("Falta AjustesDelJuego: usa Tools › Mix Lab › Build Scene"); return; }
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }

        const string AfterBuild = "Después de guardar: Tools › Mix Lab › Build Scene y luego Play.";
        const string AfterPlay = "Después de guardar: dale Play.";

        [MenuItem(Menu + "Ingredientes", priority = 20)] static void Ingredients() => Open("Ingredientes", "Assets/Editor/ContenidoDelJuego.cs", "CreateIngredients()", AfterBuild);
        [MenuItem(Menu + "Bebidas (recetas)", priority = 21)] static void Recipes() => Open("Bebidas (recetas)", "Assets/Editor/ContenidoDelJuego.cs", "CreateRecipes(", AfterBuild);
        [MenuItem(Menu + "Reacciones (textos, puntos, colores)", priority = 22)] static void Reactions() => Open("Reacciones", "Assets/Editor/ContenidoDelJuego.cs", "CreateReactions()", AfterBuild);
        [MenuItem(Menu + "Reglas químicas (qué reacción ocurre)", priority = 23)] static void Rules() => Open("Reglas químicas", "Assets/Scripts/MixLab/Core/ReactionRules.cs", "public static MixClass Classify", AfterPlay, 40);
        [MenuItem(Menu + "Orden del estante", priority = 24)] static void Shelf() => Open("Orden del estante", "Assets/Editor/MixSceneBuilder.cs", "LeftShelf =", AfterBuild, 6);

        [MenuItem(Menu + "Clientes (nombres, ropa, peinados)", priority = 40)] static void Customers() => Open("Clientes", "Assets/Scripts/MixLab/Customer/Customer.cs", "Looks =", AfterPlay);
        [MenuItem(Menu + "Público y mesas", priority = 41)] static void Crowd() => Open("Público y mesas", "Assets/Editor/MixSceneBuilder.Crowd.cs", "static readonly string[] Models", AfterBuild, 20);

        [MenuItem(Menu + "Textos del entrenamiento", priority = 60)] static void Tutorial() => Open("Textos del entrenamiento", "Assets/Scripts/MixLab/UI/MixTutorial.cs", "VrSteps =", AfterPlay);
        [MenuItem(Menu + "Textos del menú inicial", priority = 61)] static void MenuTexts() => Open("Textos del menú inicial", "Assets/Editor/MixSceneBuilder.Boards.cs", "static void BuildMainMenu", AfterBuild);
        [MenuItem(Menu + "Frases de cierre del turno", priority = 62)] static void Feedback() => Open("Frases de cierre", "Assets/Scripts/MixLab/UI/MixBoard.cs", "string Feedback()", AfterPlay);
        [MenuItem(Menu + "Avisos de eventos (hora pico, apagón)", priority = 63)] static void Events() => Open("Avisos de eventos", "Assets/Scripts/MixLab/Core/MixGameManager.cs", "IEnumerator EventLoop", AfterPlay);
        [MenuItem(Menu + "Letreros de neón del bar", priority = 64)] static void Signs() => Open("Letreros de neón", "Assets/Editor/MixSceneBuilder.Ambience.cs", "Sign_MixLab", AfterBuild, 8);

        [MenuItem(Menu + "Controles VR (verter, agitar, palancas)", priority = 80)] static void Vr() => Open("Controles VR: verter", "Assets/Scripts/MixLab/Interaction/VrPourable.cs", "pourAngle", AfterBuild, 6);
        [MenuItem(Menu + "Calidad gráfica", priority = 82)] static void Quality() => Open("Calidad gráfica", "Assets/Scripts/MixLab/Ambience/QualityGovernor.cs", "crowdPerTier =", AfterBuild, 8);
        [MenuItem(Menu + "Carpeta de canciones", priority = 83)]
        static void Songs() => EditorUtility.RevealInFinder("Assets/StreamingAssets/Musica/House");

        /// <summary>
        /// Abre la ventana con el fragmento que empieza en la línea que contiene <paramref name="find"/>.
        /// Si el fragmento abre llaves, se muestra hasta que se cierran; si no, <paramref name="lines"/> líneas.
        /// </summary>
        static void Open(string heading, string path, string find, string hint, int lines = 0)
        {
            if (!File.Exists(path)) { Debug.LogWarning("No se encontró " + path); return; }
            var all = File.ReadAllLines(path);
            int start = System.Array.FindIndex(all, l => l.Contains(find));
            if (start < 0) start = 0;
            int end = lines > 0 ? Mathf.Min(all.Length - 1, start + lines - 1) : BlockEnd(all, start);
            var w = Panel();
            w.path = path; w.heading = heading; w.hint = hint; w.firstLine = start; w.lastLine = end;
            w.text = w.original = string.Join("\n", all, start, end - start + 1);
            w.status = $"{path}  ·  líneas {start + 1} a {end + 1}";
            w.scroll = Vector2.zero;
            w.Focus();
            w.Repaint();
        }

        /// <summary>
        /// Pestaña "Cambios" pegada al Inspector (la primera vez); después queda donde se deje.
        /// Cada opción del menú carga su texto en esta misma pestaña.
        /// </summary>
        [MenuItem("Tools/Laboratorio de Mezclas/Panel de cambios", priority = 1)]
        static void OpenPanel() => Panel();

        static QuickChanges Panel()
        {
            var inspector = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.InspectorWindow");
            var w = inspector != null ? GetWindow<QuickChanges>("Cambios", true, inspector) : GetWindow<QuickChanges>("Cambios");
            w.minSize = new Vector2(320, 300);
            return w;
        }

        /// <summary>Línea donde se cierra la primera llave que se abre desde <paramref name="start"/>.</summary>
        static int BlockEnd(string[] all, int start)
        {
            int depth = 0; bool opened = false;
            for (int i = start; i < all.Length; i++)
            {
                foreach (char c in all[i])
                {
                    if (c == '{') { depth++; opened = true; }
                    else if (c == '}') depth--;
                }
                if (opened && depth <= 0) return i;
                if (!opened && i - start > 3) return Mathf.Min(all.Length - 1, start + 20);
            }
            return all.Length - 1;
        }

        void OnGUI()
        {
            if (string.IsNullOrEmpty(path)) { EditorGUILayout.HelpBox("Elige qué cambiar en Tools › Laboratorio de Mezclas › Cambiar.", MessageType.Info); return; }
            EditorGUILayout.LabelField(heading, EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(hint + "\nCambia solo lo que está entre comillas o los números; conserva comas, paréntesis y punto y coma.", MessageType.Info);
            var style = new GUIStyle(EditorStyles.textArea) { fontSize = 13, wordWrap = false };
            scroll = EditorGUILayout.BeginScrollView(scroll);
            text = EditorGUILayout.TextArea(text, style, GUILayout.ExpandHeight(true));
            EditorGUILayout.EndScrollView();
            EditorGUILayout.LabelField(status, EditorStyles.miniLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = text != original;
                if (GUILayout.Button("Guardar", GUILayout.Height(30))) Save();
                if (GUILayout.Button("Deshacer cambios", GUILayout.Height(30))) { text = original; GUI.FocusControl(null); }
                GUI.enabled = true;
                if (GUILayout.Button("Cerrar", GUILayout.Height(30), GUILayout.Width(100))) Close();
            }
        }

        void Save()
        {
            var all = new System.Collections.Generic.List<string>(File.ReadAllLines(path));
            var edited = text.Replace("\r", "").Split('\n');
            all.RemoveRange(firstLine, lastLine - firstLine + 1);
            all.InsertRange(firstLine, edited);
            File.WriteAllText(path, string.Join("\n", all) + "\n");
            lastLine = firstLine + edited.Length - 1;
            original = text;
            status = $"Guardado · {path}";
            AssetDatabase.Refresh();
        }
    }
}
