using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class VainaEsporas : MonoBehaviour
{
    private static readonly int IdInflado = Shader.PropertyToID("_Inflado");
    private static readonly int IdOpacidad = Shader.PropertyToID("_Opacidad");
    private static readonly int IdRadio = Shader.PropertyToID("_Radio");
    private static readonly int IdIntensidad = Shader.PropertyToID("_Intensidad");

    [Header("Referencias")]
    public Transform jugador;
    public Renderer rendererVaina;
    public Renderer rendererGas;
    public Renderer rendererAnillo;
    public VisualEffect esporas;
    public Material materialAberracion;

    [Header("Distancias")]
    public float distanciaAviso = 10f;
    public float distanciaExplosion = 3.5f;

    [Header("Tiempos")]
    public float duracionGas = 6f;
    public float cooldown = 4f;

    [Header("Ajustes")]
    public float opacidadGas = 0.6f;
    public float radioAnillo = 0.42f;

    private Material matVaina;
    private Material matGas;
    private Material matAnillo;
    private Vector3 escalaGas;
    private bool explotada;

    void Awake()
    {
        matVaina = rendererVaina.material;
        matGas = rendererGas.material;
        matAnillo = rendererAnillo.material;
        escalaGas = rendererGas.transform.localScale;

        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
        }
    }

    void Start()
    {
        ResetearEstado();
    }

    void OnDisable()
    {
        if (materialAberracion != null) materialAberracion.SetFloat(IdIntensidad, 0f);
    }

    void ResetearEstado()
    {
        explotada = false;
        rendererVaina.enabled = true;
        rendererGas.enabled = false;
        matVaina.SetFloat(IdInflado, 0f);
        matGas.SetFloat(IdOpacidad, 0f);
        matAnillo.SetFloat(IdOpacidad, 0f);
        matAnillo.SetFloat(IdRadio, radioAnillo);
        rendererGas.transform.localScale = escalaGas;
        if (esporas != null)
        {
            esporas.Stop();
            esporas.Reinit();
        }
        if (materialAberracion != null) materialAberracion.SetFloat(IdIntensidad, 0f);
    }

    void Update()
    {
        if (explotada || jugador == null) return;

        float d = Vector3.Distance(transform.position, jugador.position);
        float inflado = Mathf.InverseLerp(distanciaAviso, distanciaExplosion, d);

        matVaina.SetFloat(IdInflado, inflado);
        matAnillo.SetFloat(IdOpacidad, inflado * 0.8f);

        if (d <= distanciaExplosion)
        {
            StartCoroutine(Explotar());
        }
    }

    IEnumerator Explotar()
    {
        explotada = true;

        if (esporas != null)
        {
            esporas.Reinit();
            esporas.Play();
        }
        StartCoroutine(Animar(materialAberracion, IdIntensidad, 1f, 0f, 2f));
        StartCoroutine(Animar(matAnillo, IdRadio, 0.05f, 0.48f, 0.6f));
        StartCoroutine(Animar(matAnillo, IdOpacidad, 1f, 0f, 0.8f));
        StartCoroutine(MostrarGas());

        yield return Animar(matVaina, IdInflado, 1f, -1f, 0.25f);
        rendererVaina.enabled = false;

        yield return new WaitForSeconds(duracionGas);
        yield return Animar(matGas, IdOpacidad, opacidadGas, 0f, 2f);

        yield return new WaitForSeconds(cooldown);
        ResetearEstado();
    }

    IEnumerator MostrarGas()
    {
        rendererGas.enabled = true;
        float duracion = 1.2f;
        float t = 0f;
        Transform gas = rendererGas.transform;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duracion);
            gas.localScale = Vector3.Lerp(escalaGas * 0.2f, escalaGas, k);
            matGas.SetFloat(IdOpacidad, Mathf.Lerp(0f, opacidadGas, k));
            yield return null;
        }
    }

    IEnumerator Animar(Material mat, int id, float desde, float hasta, float duracion)
    {
        if (mat == null) yield break;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            mat.SetFloat(id, Mathf.Lerp(desde, hasta, t / duracion));
            yield return null;
        }
        mat.SetFloat(id, hasta);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaAviso);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaExplosion);
    }
}
