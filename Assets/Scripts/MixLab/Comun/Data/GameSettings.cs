using UnityEngine;

namespace MixLab
{
    /// <summary>
    /// AJUSTES DEL JUEGO: todos los números que se suelen cambiar están aquí, en un solo lugar.
    /// Se editan en Unity seleccionando Assets/Resources/AjustesDelJuego (Inspector), sin tocar código.
    /// </summary>
    [CreateAssetMenu(fileName = "AjustesDelJuego", menuName = "Mix Lab/Ajustes del juego")]
    public class GameSettings : ScriptableObject
    {
        [Header("Turno")]
        [Tooltip("Segundos que dura el turno")] public float duracionTurno = 240f;
        [Tooltip("Segundos de paciencia del cliente por pedido")] public float pacienciaPorPedido = 50f;
        [Tooltip("Desmayos que suspenden el turno")] public int desmayosParaPerder = 3;

        [Header("Puntos")]
        [Tooltip("Puntos de un pedido perfecto")] public int puntosPedidoPerfecto = 100;
        [Tooltip("Bono máximo por rapidez (con la paciencia llena)")] public int bonoRapidezMaximo = 50;
        [Tooltip("Bono por servir una mezcla estabilizada con frío")] public int bonoEstabilizar = 20;
        [Tooltip("Puntos que se pierden si el cliente se cansa de esperar")] public int castigoPaciencia = 30;
        [Tooltip("Puntos que se pierden si el vaso estalla en la estación")] public int castigoExplosion = 30;

        [Header("Eventos inesperados")]
        [Tooltip("Segundos hasta el primer evento")] public float primerEvento = 40f;
        [Tooltip("Segundos entre un evento y el siguiente")] public float esperaEntreEventos = 45f;
        [Tooltip("Segundos que dura la hora pico")] public float duracionHoraPico = 12f;
        [Tooltip("Qué tan rápido baja la paciencia en hora pico (2 = el doble)")] public float rapidezHoraPico = 2.2f;
        [Tooltip("Segundos que dura el apagón")] public float duracionApagon = 9f;

        [Header("Mezclas inestables")]
        [Tooltip("Segundos de cuenta regresiva antes de que el vaso estalle")] public float cuentaRegresiva = 9f;

        [Header("Clientes")]
        [Tooltip("Mínimo de pedidos antes de que cambie el cliente")] public int pedidosPorClienteMin = 2;
        [Tooltip("Máximo de pedidos antes de que cambie el cliente")] public int pedidosPorClienteMax = 3;

        public const string ResourceName = "AjustesDelJuego";
        static GameSettings current;

        /// <summary>Los ajustes en uso (si el archivo no existe, se usan los valores por defecto).</summary>
        public static GameSettings Current
        {
            get
            {
                if (current == null) current = Resources.Load<GameSettings>(ResourceName);
                if (current == null) current = CreateInstance<GameSettings>();
                return current;
            }
        }
    }
}
