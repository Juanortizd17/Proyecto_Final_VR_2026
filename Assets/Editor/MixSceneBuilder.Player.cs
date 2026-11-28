using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using SB = MixLab.EditorTools.BuildKit;

namespace MixLab.EditorTools
{
    /// <summary>
    /// Jugador y manos (Meta Quest con XR Interaction Toolkit): XR Origin de los Starter Assets
    /// (visor, manos, locomoción, teletransporte, rayos), botellas y vaso agarrables, palancas que se
    /// arrastran, posavasos con socket y zona de teletransporte.
    /// </summary>
    public static partial class MixSceneBuilder
    {
        const string RigPrefab = "Assets/Samples/XR Interaction Toolkit/3.0.8/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";

        /// <summary>XR Origin en el puesto de la barra, mirando al cliente.</summary>
        static GameObject BuildPlayerRig(Transform managers, out Camera cam)
        {
            var root = new GameObject("--- JUGADOR ---").transform;
            new GameObject("XR Interaction Manager", typeof(XRInteractionManager)).transform.SetParent(root);
            cam = null;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPrefab);
            if (prefab == null) { Debug.LogWarning("[MixSceneBuilder] Falta el XR Origin de los Starter Assets: " + RigPrefab); return null; }
            var rig = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            rig.transform.SetParent(root);
            rig.transform.SetPositionAndRotation(PlayerStart, Quaternion.identity);
            cam = rig.GetComponentInChildren<Camera>(true);
            if (cam)
            {
                cam.nearClipPlane = 0.02f; cam.farClipPlane = 40f;
                cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.05f, 0.04f, 0.09f);
                SB.rigCamera = cam;
            }
            var player = new GameObject("PlayerRig");
            player.transform.SetParent(managers);
            player.AddComponent<PlayerRig>().Setup(rig, cam);
            return rig;
        }

        /// <summary>Componentes de XR Interaction Toolkit del bar: lo que se agarra, las palancas y el socket.</summary>
        static void BuildHandInteractions(Transform managers, GameObject rig, Camera cam, MixGlass glass, TemperatureLever lever)
        {
            var root = GameObject.Find("--- JUGADOR ---").transform;

            // Ingredientes: se agarran y se vierten inclinándolos sobre el vaso
            foreach (var bottle in Object.FindObjectsByType<Bottle>(FindObjectsSortMode.InstanceID))
                bottle.gameObject.AddComponent<VrPourable>().Setup(AddGrab(bottle.gameObject));

            // Vaso: se agarra, se agita sacudiéndolo, se vacía volteándolo
            glass.gameObject.AddComponent<VrGlass>().Setup(AddGrab(glass.gameObject));

            // Palancas: se agarran y se arrastran
            foreach (var t in new[] { lever.gameObject, Object.FindFirstObjectByType<ShakeLever>().gameObject })
            {
                var simple = t.AddComponent<XRSimpleInteractable>();
                t.AddComponent<VrLever>().Setup(simple, t.GetComponent<TemperatureLever>(), t.GetComponent<ShakeLever>());
            }

            // Posavasos del cliente: socket que sirve la bebida al encajar el vaso
            var coaster = GameObject.Find("Coaster");
            var socketGo = new GameObject("CoasterSocket");
            socketGo.transform.SetParent(root);
            socketGo.transform.position = coaster ? coaster.transform.position + Vector3.up * 0.004f : new Vector3(0f, Top, 1.02f);
            var trigger = socketGo.AddComponent<SphereCollider>();
            trigger.isTrigger = true; trigger.radius = 0.13f; trigger.center = new Vector3(0f, 0.07f, 0f);
            socketGo.AddComponent<CoasterSocket>().SetGlass(glass);

            // Zona de teletransporte detrás de la barra (invisible)
            var zone = new GameObject("TeleportZone");
            zone.transform.SetParent(root);
            zone.transform.position = new Vector3(0f, -0.01f, -0.25f);
            var box = zone.AddComponent<BoxCollider>(); box.size = new Vector3(3.8f, 0.02f, 1.4f);
            zone.AddComponent<TeleportationArea>();
        }

        static XRGrabInteractable AddGrab(GameObject go)
        {
            var rb = go.GetComponent<Rigidbody>();
            if (rb == null) rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.useGravity = false;
            rb.interpolation = RigidbodyInterpolation.None;
            var grab = go.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
            grab.throwOnDetach = false;
            grab.useDynamicAttach = true;
            grab.retainTransformParent = true;
            return grab;
        }
    }
}
