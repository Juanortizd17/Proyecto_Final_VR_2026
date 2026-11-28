using System.Collections.Generic;
using System.Linq;
using MixLab;
using UnityEditor;
using UnityEngine;
using SB = MixLab.EditorTools.BuildKit;

namespace MixLab.EditorTools
{
    // =========================================================================================
    //  CONTENIDO DEL JUEGO: INGREDIENTES, BEBIDAS (RECETAS) Y REACCIONES
    // -----------------------------------------------------------------------------------------
    //  Aquí está TODO lo que el jugador mezcla, lo que piden los clientes y cómo reaccionan.
    //  Cada línea "Add(...)" es un ingrediente, una bebida o una reacción.
    //
    //  Después de cambiar algo:  Unity › menú Tools › Mix Lab › Build Scene
    //  (regenera los archivos de datos y la escena; las botellas del estante salen solas).
    //
    //  Las REGLAS que deciden qué reacción ocurre están en Scripts/MixLab/Comun/Core/ReactionRules.cs
    //  Los números del juego (tiempo, puntos, eventos) están en Assets/Resources/AjustesDelJuego.
    // =========================================================================================
    public static partial class MixSceneBuilder
    {
        // =====================================================================
        // Datos (ScriptableObjects)
        // =====================================================================

        static T Asset<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); }
            return a;
        }

        /// <summary>
        /// Crea Assets/Resources/AjustesDelJuego.asset si no existe. Nunca lo sobrescribe:
        /// los cambios que se hagan ahí en el Inspector se conservan al regenerar la escena.
        /// </summary>
        static void EnsureSettings()
        {
            const string path = "Assets/Resources/" + GameSettings.ResourceName + ".asset";
            if (AssetDatabase.LoadAssetAtPath<GameSettings>(path) != null) return;
            SB.EnsureFolder("Assets/Resources");
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<GameSettings>(), path);
            AssetDatabase.SaveAssets();
        }

        static Dictionary<string, IngredientData> CreateIngredients()
        {
            var d = new Dictionary<string, IngredientData>();
            void Add(string id, string name, string tag, Color c, MixProps p)
            {
                var a = Asset<IngredientData>($"{DataDir}/Ingredients/{id}.asset");
                a.displayName = name; a.tag = tag; a.color = c; a.props = p;
                EditorUtility.SetDirty(a);
                d[id] = a;
            }
            Add("Agua", "Agua", "neutral", new Color(0.44f, 0.75f, 1f), new MixProps { water = 1 });
            Add("Hielo", "Hielo", "frío", new Color(0.84f, 0.95f, 1f), new MixProps { cold = 1 });
            Add("Limon", "Limón", "ácido", new Color(0.91f, 0.94f, 0.37f), new MixProps { acid = 1 });
            Add("Naranja", "Naranja", "frutal", new Color(1f, 0.6f, 0.15f), new MixProps { fruit = 1 });
            Add("Menta", "Menta", "fresca", new Color(0.27f, 0.81f, 0.53f), new MixProps { mint = 1 });
            Add("Leche", "Leche", "lácteo", new Color(0.98f, 0.96f, 0.91f), new MixProps { dairy = 1 });
            Add("Cafe", "Café", "cafeína", new Color(0.35f, 0.2f, 0.13f), new MixProps { caffeine = 1 });
            Add("Azucar", "Azúcar", "dulce", new Color(1f, 0.97f, 0.9f), new MixProps { sweet = 1 });
            Add("Soda", "Soda", "gas", new Color(0.75f, 0.91f, 0.82f), new MixProps { gas = 1 });
            Add("Cola", "Cola", "gas + cafeína", new Color(0.27f, 0.13f, 0.09f), new MixProps { gas = 1, caffeine = 1 });
            Add("Cerveza", "Cerveza", "alcohol + gas", new Color(0.95f, 0.74f, 0.22f), new MixProps { alcohol = 1, gas = 1 });
            Add("Ron", "Ron", "alcohol", new Color(0.78f, 0.52f, 0.23f), new MixProps { alcohol = 1 });
            Add("Tequila", "Tequila", "alcohol ×2", new Color(0.95f, 0.87f, 0.61f), new MixProps { alcohol = 2 });
            Add("Aji", "Ají", "picante", new Color(1f, 0.42f, 0.24f), new MixProps { spicy = 1 });
            Add("SalsaDiablo", "Salsa del Diablo", "picante ×3", new Color(0.7f, 0.07f, 0.11f), new MixProps { spicy = 3 });
            Add("Efervescente", "Efervescente", "reactiva", new Color(1f, 1f, 1f), new MixProps { fizz = 1 });
            Add("Coco", "Crema de coco", "frutal + dulce", new Color(0.97f, 0.95f, 0.88f), new MixProps { fruit = 1, sweet = 1 });
            Add("Pina", "Piña", "frutal", new Color(1f, 0.85f, 0.25f), new MixProps { fruit = 1 });
            Add("Vino", "Vino tinto", "alcohol + frutal", new Color(0.5f, 0.08f, 0.2f), new MixProps { alcohol = 1, fruit = 1 });
            return d;
        }

        static RecipeData[] CreateRecipes(Dictionary<string, IngredientData> ing)
        {
            var list = new List<RecipeData>();
            void Add(string id, string name, string request, Temperature? temp, params string[] items)
            {
                var a = Asset<RecipeData>($"{DataDir}/Recipes/{id}.asset");
                a.displayName = name; a.requestLine = request;
                a.needsTemperature = temp.HasValue; a.temperature = temp ?? Temperature.Ambiente;
                a.ingredients = items.Select(i => ing[i]).ToArray();
                EditorUtility.SetDirty(a);
                list.Add(a);
            }
            Temperature? hot = Temperature.Caliente, cold = Temperature.Frio;
            Add("LimonadaHelada", "Limonada helada", "una limonada helada", null, "Agua", "Limon", "Hielo");
            Add("Mojito", "Mojito", "un mojito", null, "Ron", "Menta", "Limon", "Soda");
            Add("CafeConLeche", "Café con leche", "un café con leche bien caliente", hot, "Cafe", "Leche");
            Add("Michelada", "Michelada", "una michelada", null, "Cerveza", "Limon", "Aji");
            Add("SodaLimon", "Soda con limón", "una soda con limón", null, "Soda", "Limon");
            Add("AguaMenta", "Agua de menta", "un agua de menta bien fría", cold, "Agua", "Menta");
            Add("Carajillo", "Carajillo", "un carajillo caliente", hot, "Cafe", "Ron");
            Add("CubaLibre", "Cuba libre", "un cuba libre", null, "Ron", "Cola", "Hielo");
            Add("TequilaSunrise", "Tequila sunrise", "un tequila sunrise", null, "Tequila", "Naranja", "Hielo");
            Add("Naranjada", "Naranjada", "una naranjada", null, "Naranja", "Agua", "Azucar");
            Add("CafeHelado", "Café helado", "un café helado", null, "Cafe", "Leche", "Hielo", "Azucar");
            Add("LecheMerengada", "Leche merengada", "una leche merengada bien fría", cold, "Leche", "Azucar");
            Add("Refajo", "Refajo", "un refajo", null, "Cerveza", "Cola");
            Add("Margarita", "Margarita", "una margarita", null, "Tequila", "Limon", "Hielo");
            Add("Aguapanela", "Aguapanela con limón", "una aguapanela con limón bien caliente", hot, "Agua", "Azucar", "Limon");
            Add("Ponche", "Ponche caliente", "un ponche caliente", hot, "Ron", "Naranja", "Azucar");
            Add("ColaHielo", "Cola con hielo", "una cola con hielo", null, "Cola", "Hielo");
            Add("MentaFrappe", "Frappé de menta", "un frappé de menta", null, "Menta", "Leche", "Hielo", "Azucar");
            Add("Sangrita", "Sangrita", "una sangrita", null, "Naranja", "Limon", "Aji");
            Add("EspressoDoble", "Espresso doble", "un espresso doble caliente", hot, "Cafe", "Cafe");
            Add("Tinto", "Tinto", "un tinto bien caliente", hot, "Cafe", "Agua");
            Add("Capuchino", "Capuchino dulce", "un capuchino dulce caliente", hot, "Cafe", "Leche", "Azucar");
            Add("CafeIrlandes", "Café irlandés", "un café irlandés caliente", hot, "Cafe", "Ron", "Leche", "Azucar");
            Add("Canelazo", "Canelazo", "un canelazo bien caliente", hot, "Ron", "Agua", "Azucar", "Limon");
            Add("LimonadaMenta", "Limonada de menta", "una limonada de menta", null, "Agua", "Limon", "Menta", "Hielo");
            Add("Clara", "Clara con limón", "una clara con limón", null, "Cerveza", "Soda", "Limon");
            Add("Chelada", "Chelada", "una chelada", null, "Cerveza", "Limon", "Hielo");
            Add("Paloma", "Paloma", "una paloma", null, "Tequila", "Soda", "Limon", "Hielo");
            Add("RonNaranja", "Ron con naranja", "un ron con naranja", null, "Ron", "Naranja", "Hielo");
            Add("NaranjaEspumosa", "Naranja espumosa", "una naranja espumosa", null, "Naranja", "Soda", "Hielo");
            Add("PinaColada", "Piña colada", "una piña colada", null, "Ron", "Coco", "Pina", "Hielo");
            Add("LimonadaCoco", "Limonada de coco", "una limonada de coco", null, "Coco", "Limon", "Agua", "Hielo");
            Add("CocoLoco", "Coco loco", "un coco loco", null, "Tequila", "Coco", "Hielo");
            Add("JugoPina", "Jugo de piña", "un jugo de piña", null, "Pina", "Agua", "Azucar");
            Add("TintoVerano", "Tinto de verano", "un tinto de verano", null, "Vino", "Soda", "Limon", "Hielo");
            Add("Sangria", "Sangría", "una sangría", null, "Vino", "Naranja", "Pina", "Azucar");
            Add("Calimocho", "Calimocho", "un calimocho", null, "Vino", "Cola");
            Add("VinoCaliente", "Vino caliente", "un vino caliente", hot, "Vino", "Naranja", "Azucar");
            return list.ToArray();
        }

        static ReactionData[] CreateReactions()
        {
            var list = new List<ReactionData>();
            void Add(ReactionId id, string name, string hint, string line, int pts, bool ko, Color skin, Color book, float dur)
            {
                var a = Asset<ReactionData>($"{DataDir}/Reactions/{id}.asset");
                a.id = id; a.displayName = name; a.hint = hint; a.customerLine = line; a.points = pts; a.knockout = ko;
                a.skinColor = skin; a.bookColor = book; a.duration = dur;
                EditorUtility.SetDirty(a);
                list.Add(a);
            }
            Add(ReactionId.Perfecto, "Pedido perfecto", "Exactamente lo que pidió", "¡Exactamente lo que pedí! Diez de diez.", 100, false, Skin, new Color(0.5f, 0.88f, 0.54f), 2.6f);
            Add(ReactionId.Picante, "Picante", "Un toque de ají", "¡Fff… fff…! Me arde la lengua… ¡se me duermen los labios!", -20, false, new Color(1f, 0.56f, 0.45f), new Color(1f, 0.54f, 0.36f), 3.2f);
            Add(ReactionId.Infierno, "Picante infernal", "Salsa del Diablo", "¡¡AAAGH!! ¡ME QUEMA LA GARGANTA! ¡¡AGUA, AGUA!!", -50, false, new Color(1f, 0.3f, 0.25f), new Color(1f, 0.23f, 0.19f), 3.6f);
            Add(ReactionId.Explosion, "Explosión efervescente", "Gas + efervescente, sin frío", "¡*Cof, cof*! ¡Se me metió por la nariz! ¡Arde!", -50, false, new Color(0.96f, 0.72f, 0.56f), new Color(0.85f, 0.95f, 0.77f), 3.4f);
            Add(ReactionId.Borracho, "Mareo total", "Demasiado alcohol", "Hip… todo da vueltas… creo que voy a… *buurp*", -50, false, new Color(0.97f, 0.69f, 0.63f), new Color(1f, 0.62f, 0.69f), 3.8f);
            Add(ReactionId.Alegre, "Alegrito", "Un poco de alcohol", "Ooh, esto está bueno… hic.", 10, false, new Color(0.97f, 0.72f, 0.64f), new Color(1f, 0.75f, 0.8f), 3f);
            Add(ReactionId.Nausea, "Náusea verde", "Leche + limón", "Ay no… ay no… la leche cortada… ¡BUAAAGH!", -50, false, new Color(0.66f, 0.85f, 0.42f), new Color(0.66f, 0.85f, 0.42f), 3.6f);
            Add(ReactionId.Congelado, "Cerebro congelado", "Menta + frío", "B-b-brrr… s-se me congeló el ce-cerebro.", -20, false, new Color(0.66f, 0.85f, 0.97f), new Color(0.62f, 0.83f, 0.96f), 3.2f);
            Add(ReactionId.Hiper, "Sobredosis de café", "Doble cafeína", "¡¡EL CORAZÓN SE ME VA A SALIR!! ¡¿LO OYES?! ¡¿LO OYES?!", -20, false, Skin, new Color(0.62f, 0.42f, 0.28f), 3.2f);
            Add(ReactionId.Azucar, "Subidón de azúcar", "Triple azúcar", "¡¡WIIII!! ¡Quiero correr una maratón!", -20, false, Skin, new Color(1f, 0.7f, 0.85f), 3.2f);
            Add(ReactionId.Bailarin, "Fiebre de baile", "Cafeína + alcohol", "¡Súbele a esa música! ¡Esta es mi canción!", 10, false, new Color(0.98f, 0.72f, 0.62f), new Color(0.75f, 0.5f, 1f), 3.8f);
            Add(ReactionId.Hipo, "Ataque de hipo", "Doble gas", "¡Hip!… perdón… ¡HIP!… ¿tienes un vaso de… ¡hip!?", -20, false, new Color(0.98f, 0.74f, 0.66f), new Color(0.55f, 0.85f, 1f), 3.4f);
            Add(ReactionId.Agrio, "Cara de limón", "Doble ácido", "¡Mmmgh! Se me arrugó hasta el apellido.", -20, false, new Color(0.95f, 0.88f, 0.5f), new Color(0.93f, 0.92f, 0.35f), 3.2f);
            Add(ReactionId.Dormido, "Sueño profundo", "Leche tibia o doble leche", "Zzz… cinco minuticos más, mamá… zzz…", -20, false, new Color(0.93f, 0.78f, 0.7f), new Color(0.6f, 0.62f, 0.9f), 3.8f);
            Add(ReactionId.Llamarada, "Llamarada", "Alcohol fuerte + caliente, sin hielo", "¡¡ME QUEMO, ME QUEMO!! … *cof, cof* … ¿y mis cejas?", -50, false, new Color(0.8f, 0.71f, 0.67f), new Color(1f, 0.6f, 0.1f), 4.6f);
            Add(ReactionId.Desmayo, "Desmayo fulminante", "Salsa del Diablo + alcohol", "Ghhk… ghh… (ojos en blanco)", -100, true, new Color(0.92f, 0.86f, 0.78f), new Color(1f, 0.84f, 0.29f), 4.6f);
            Add(ReactionId.SinChiste, "Sin chiste", "Nada especial", "Mmm… sabe a nada. ¿Esto era lo que pedí?", 0, false, Skin, Muted, 2.6f);
            return list.ToArray();
        }

    }
}
