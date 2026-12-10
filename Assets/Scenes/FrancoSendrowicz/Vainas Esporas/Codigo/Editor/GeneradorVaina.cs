using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

public static class GeneradorVaina
{
    const string Carpeta = "Assets/Scenes/FrancoSendrowicz/Vainas Esporas";
    const string RutaFBX = Carpeta + "/Visual/Vaina.fbx";
    const string RutaVFX = Carpeta + "/Visual/VFX_Esporas.vfx";

    const float AlturaPiso = 0.69f;
    const float EscalaVaina = 2.5f;
    const float DistanciaExplosion = 3.5f;
    const float DistanciaAviso = 10f;
    const float Hundir = 0.08f;

    [MenuItem("Tools/Vaina Esporas/Armar en escena")]
    public static void ArmarEnEscena()
    {
        Mesh mesh = null;
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(RutaFBX))
            if (o is Mesh m) { mesh = m; break; }
        if (mesh == null) { Debug.LogError("No encuentro la malla en " + RutaFBX); return; }

        Material matVaina = AssetDatabase.LoadAssetAtPath<Material>(Carpeta + "/Visual/MAT_Vaina.mat");
        Material matGas = AssetDatabase.LoadAssetAtPath<Material>(Carpeta + "/Visual/MAT_Gas.mat");
        Material matAnillo = AssetDatabase.LoadAssetAtPath<Material>(Carpeta + "/Visual/MAT_Anillo.mat");
        Material matPP = AssetDatabase.LoadAssetAtPath<Material>(Carpeta + "/Visual/MAT_PP_Aberracion.mat");

        GameObject jugador = GameObject.Find("Player");

        Vector3 pos;
        if (Selection.activeTransform != null) pos = Selection.activeTransform.position;
        else if (jugador != null) pos = jugador.transform.position + jugador.transform.forward * 12f;
        else pos = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;

        var raiz = new GameObject("Vaina_Esporas");
        Undo.RegisterCreatedObjectUndo(raiz, "Armar Vaina Esporas");
        raiz.transform.position = pos;

        var vaina = new GameObject("Vaina");
        vaina.transform.SetParent(raiz.transform, false);
        vaina.AddComponent<MeshFilter>().sharedMesh = mesh;
        var rVaina = vaina.AddComponent<MeshRenderer>();
        rVaina.sharedMaterial = matVaina;

        var gas = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        gas.name = "Gas";
        Object.DestroyImmediate(gas.GetComponent<Collider>());
        gas.transform.SetParent(raiz.transform, false);
        var rGas = gas.GetComponent<MeshRenderer>();
        rGas.sharedMaterial = matGas;
        rGas.shadowCastingMode = ShadowCastingMode.Off;
        rGas.receiveShadows = false;

        var anillo = GameObject.CreatePrimitive(PrimitiveType.Quad);
        anillo.name = "AnilloPeligro";
        Object.DestroyImmediate(anillo.GetComponent<Collider>());
        anillo.transform.SetParent(raiz.transform, false);
        anillo.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var rAnillo = anillo.GetComponent<MeshRenderer>();
        rAnillo.sharedMaterial = matAnillo;
        rAnillo.shadowCastingMode = ShadowCastingMode.Off;
        rAnillo.receiveShadows = false;

        var script = raiz.AddComponent<VainaEsporas>();
        script.jugador = jugador != null ? jugador.transform : null;
        script.rendererVaina = rVaina;
        script.rendererGas = rGas;
        script.rendererAnillo = rAnillo;
        script.materialAberracion = matPP;

        Ajustar(script);
        Selection.activeGameObject = raiz;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(raiz.scene);
    }

    [MenuItem("Tools/Vaina Esporas/Ajustar tamaño y apoyar en el piso")]
    public static void AjustarSeleccionada()
    {
        VainaEsporas v = Selection.activeTransform != null
            ? Selection.activeTransform.GetComponentInParent<VainaEsporas>()
            : null;
        if (v == null)
        {
            foreach (VainaEsporas otra in Object.FindObjectsByType<VainaEsporas>(FindObjectsSortMode.None))
                if (otra.isActiveAndEnabled) { v = otra; break; }
        }
        if (v == null) { Debug.LogError("Seleccioná un Vaina_Esporas"); return; }
        Ajustar(v);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(v.gameObject.scene);
        Selection.activeGameObject = v.gameObject;
    }

    static void Ajustar(VainaEsporas v)
    {
        Transform raiz = v.transform;
        Undo.RegisterFullObjectHierarchyUndo(raiz.gameObject, "Ajustar Vaina");
        raiz.localScale = Vector3.one;

        RaycastHit[] hits = Physics.RaycastAll(raiz.position + Vector3.up * 6f, Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore);
        float mejor = float.MaxValue;
        bool encontrado = false;
        Vector3 piso = raiz.position;
        foreach (RaycastHit h in hits)
        {
            Transform t = h.collider.transform;
            if (t.IsChildOf(raiz)) continue;
            if (t.GetComponentInParent<VainaEsporas>() != null) continue;
            if (v.jugador != null && t.IsChildOf(v.jugador)) continue;
            if (h.collider.CompareTag("Player")) continue;
            if (h.distance < mejor) { mejor = h.distance; piso = h.point; encontrado = true; }
        }
        if (encontrado) raiz.position = piso;

        float s = EscalaVaina;
        float centro = (AlturaPiso - Hundir) * s;

        if (v.rendererVaina != null)
        {
            v.rendererVaina.transform.localPosition = new Vector3(0, centro, 0);
            v.rendererVaina.transform.localScale = Vector3.one * s;
        }
        Undo.RecordObject(v, "Ajustar Vaina");
        v.esporas = PrepararEsporas(raiz);
        v.esporas.transform.localPosition = new Vector3(0, centro, 0);
        v.esporas.transform.localScale = Vector3.one * (s * 0.8f);
        if (v.rendererGas != null)
        {
            v.rendererGas.transform.localPosition = new Vector3(0, centro, 0);
            v.rendererGas.transform.localScale = Vector3.one * (DistanciaExplosion * 2.4f);
        }
        if (v.rendererAnillo != null)
        {
            float e = DistanciaExplosion / v.radioAnillo;
            v.rendererAnillo.transform.localPosition = new Vector3(0, 0.05f, 0);
            v.rendererAnillo.transform.localScale = new Vector3(e, e, 1);
        }

        Undo.RecordObject(v, "Ajustar Vaina");
        v.distanciaExplosion = DistanciaExplosion;
        v.distanciaAviso = DistanciaAviso;
        EditorUtility.SetDirty(v);
    }

    static VisualEffect PrepararEsporas(Transform raiz)
    {
        Transform t = raiz.Find("Esporas");
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = new GameObject("Esporas");
            Undo.RegisterCreatedObjectUndo(go, "Esporas");
            go.transform.SetParent(raiz, false);
        }

        var psr = go.GetComponent<ParticleSystemRenderer>();
        if (psr != null) Undo.DestroyObjectImmediate(psr);
        var ps = go.GetComponent<ParticleSystem>();
        if (ps != null) Undo.DestroyObjectImmediate(ps);

        var vfx = go.GetComponent<VisualEffect>();
        if (vfx == null) vfx = Undo.AddComponent<VisualEffect>(go);
        vfx.visualEffectAsset = AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(RutaVFX);

        var so = new SerializedObject(vfx);
        SerializedProperty evento = so.FindProperty("m_InitialEventName");
        SerializedProperty override_ = so.FindProperty("m_InitialEventNameOverriden");
        if (evento != null) evento.stringValue = "";
        if (override_ != null) override_.boolValue = true;
        so.ApplyModifiedProperties();
        if (evento == null) Debug.LogWarning("No encontré m_InitialEventName en VisualEffect");
        return vfx;
    }
}
