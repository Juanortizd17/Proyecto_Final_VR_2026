using System.Collections;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Management;

namespace MixLab
{
    /// <summary>
    /// Jugador (XR Origin de XR Interaction Toolkit): visor, manos, locomoción y rayos.
    /// Al arrancar se asegura de que OpenXR esté activo y coloca la cabeza en el puesto de la barra,
    /// mirando al cliente, sin importar dónde esté parada la persona en su habitación.
    /// </summary>
    public class PlayerRig : MonoBehaviour
    {
        [SerializeField] GameObject xrOrigin;
        [SerializeField] Camera xrCamera;

        /// <summary>true cuando la cabeza ya quedó en el puesto de trabajo (el menú se coloca después).</summary>
        public static bool Placed { get; private set; }

        /// <summary>Altura mínima de los ojos: jugando sentado, el juego sube la vista a la de alguien de pie.</summary>
        const float SeatedEyeHeight = 1.6f;

        public void Setup(GameObject origin, Camera cam) { xrOrigin = origin; xrCamera = cam; }

        IEnumerator Start()
        {
            Placed = false;
            // Por si OpenXR no arrancó solo (por ejemplo, el Quest se conectó tarde por Link)
            var manager = XRGeneralSettings.Instance ? XRGeneralSettings.Instance.Manager : null;
            if (!Application.isBatchMode && manager != null && manager.activeLoader == null)
            {
                yield return manager.InitializeLoader();
                if (manager.activeLoader != null) manager.StartSubsystems();
            }
            if (xrCamera)
                foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                    if (c.renderMode == RenderMode.WorldSpace) c.worldCamera = xrCamera;
            if (!XRSettings.isDeviceActive && !Application.isBatchMode)
                Debug.LogWarning("[PlayerRig] No se detectó el visor: conecta el Quest (o activa Quest Link) y vuelve a abrir el juego.");
            yield return PlaceAtStation();
        }

        /// <summary>
        /// Se espera a que el visor reporte la cabeza y se mueve el XR Origin para que la cámara quede en el
        /// puesto, mirando al cliente, conservando la estatura real (o la de alguien de pie si se juega sentado).
        /// </summary>
        IEnumerator PlaceAtStation()
        {
            var origin = xrOrigin ? xrOrigin.GetComponent<Unity.XR.CoreUtils.XROrigin>() : null;
            if (origin == null) { Placed = true; yield break; }
            Vector3 station = xrOrigin.transform.position;          // el generador deja el rig en el puesto
            origin.RequestedTrackingOriginMode = Unity.XR.CoreUtils.XROrigin.TrackingOriginMode.Floor;
            var cam = xrCamera ? xrCamera.transform : null;
            for (float t = 0f; t < 2f && cam && cam.localPosition.sqrMagnitude < 0.0001f; t += Time.unscaledDeltaTime) yield return null;
            yield return null;
            if (cam)
            {
                origin.MatchOriginUpCameraForward(Vector3.up, Vector3.forward);
                float eyes = Mathf.Max(cam.position.y, SeatedEyeHeight);
                origin.MoveCameraToWorldLocation(new Vector3(station.x, eyes, station.z));
                Debug.Log($"[PlayerRig] Jugador colocado en el puesto (ojos a {cam.position.y:0.00} m)");
            }
            Placed = true;
        }
    }
}
