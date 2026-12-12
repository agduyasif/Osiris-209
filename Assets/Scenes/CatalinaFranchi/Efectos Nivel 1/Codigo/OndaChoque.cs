using System.Collections;
using UnityEngine;

// Onda de choque en pantalla (Catalina Franchi - Efectos Nivel 1).
// Maneja el material de SH_PP_OndaChoque, que dibuja el Full Screen Pass de PC_Renderer.
// El pase está siempre activo, pero con Intensidad = 0 no distorsiona nada.
// Lanzar(punto) pone el Centro donde está ese punto en la pantalla y anima Radio e Intensidad.
public class OndaChoque : MonoBehaviour
{
    [SerializeField] Material materialOnda;            // MAT_PP_OndaChoque (el mismo del Full Screen Pass)
    [SerializeField] float duracion = 0.8f;
    [SerializeField] float radioFinal = 1.2f;

    static readonly int idCentro = Shader.PropertyToID("_Centro");
    static readonly int idRadio = Shader.PropertyToID("_Radio");
    static readonly int idIntensidad = Shader.PropertyToID("_Intensidad");

    Coroutine animacion;

    // Al cargar la escena (también al morir y reaparecer) la onda arranca apagada.
    void Awake()
    {
        Reiniciar();
    }

    // Si el objeto se apaga o se sale de Play, el material vuelve a sus valores de reposo
    // (el material es un asset: así no queda guardado con la onda a mitad de camino).
    void OnDisable()
    {
        if (animacion != null) StopCoroutine(animacion);
        animacion = null;
        Reiniciar();
    }

    public void Lanzar(Vector3 puntoMundo)
    {
        Camera camara = Camera.main;
        if (camara == null || materialOnda == null) return;

        // Mundo -> pantalla: (0,0) abajo a la izquierda y (1,1) arriba a la derecha, igual que las UV del shader.
        Vector3 vp = camara.WorldToViewportPoint(puntoMundo);
        if (vp.z < 0f) return;                            // el punto está detrás de la cámara: no se ve la onda

        materialOnda.SetVector(idCentro, new Vector4(vp.x, vp.y, 0f, 0f));
        if (animacion != null) StopCoroutine(animacion);
        animacion = StartCoroutine(Animar());
    }

    IEnumerator Animar()
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float avance = Mathf.Clamp01(t / duracion);
            materialOnda.SetFloat(idRadio, Mathf.Lerp(0f, radioFinal, avance));  // el anillo se agranda
            materialOnda.SetFloat(idIntensidad, 1f - avance);                     // y se va apagando
            yield return null;
        }
        animacion = null;
        Reiniciar();
    }

    void Reiniciar()
    {
        if (materialOnda == null) return;
        materialOnda.SetVector(idCentro, new Vector4(0.5f, 0.5f, 0f, 0f));
        materialOnda.SetFloat(idRadio, 0f);
        materialOnda.SetFloat(idIntensidad, 0f);
    }

    // Solo para probar desde el Inspector: lanza la onda 10 m delante de la cámara, para que siempre se vea.
    [ContextMenu("Probar onda")]
    void ProbarOnda()
    {
        Camera camara = Camera.main;
        if (Application.isPlaying && camara != null)
            Lanzar(camara.transform.position + camara.transform.forward * 10f);
    }
}
