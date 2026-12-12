using UnityEngine;

// Corriente de viento visible (Catalina Franchi - Efectos Nivel 1).
// Va en un volumen (cubo) con SH_Corriente_Viento ubicado sobre una ZonaViento.
// Sigue el ciclo real del viento: cuando VientoCiclico3D está prendido, la corriente aparece;
// cuando se apaga, Opacidad baja a 0. Usa MaterialPropertyBlock: el material no se modifica.
[RequireComponent(typeof(Renderer))]
public class CorrienteViento : MonoBehaviour
{
    [SerializeField] VientoCiclico3D zonaViento;          // si queda vacío, busca la zona más cercana
    [SerializeField, Range(0f, 1f)] float opacidadMaxima = 0.35f;
    [SerializeField] float velocidadFundido = 2f;          // cuánto cambia la opacidad por segundo

    static readonly int idOpacidad = Shader.PropertyToID("_Opacidad");

    Renderer rend;
    MaterialPropertyBlock bloque;
    float opacidad;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        bloque = new MaterialPropertyBlock();
        if (zonaViento == null) zonaViento = BuscarZonaCercana();
        AplicarOpacidad(0f);
    }

    void Update()
    {
        float objetivo = (zonaViento != null && zonaViento.VientoPrendido) ? opacidadMaxima : 0f;
        opacidad = Mathf.MoveTowards(opacidad, objetivo, velocidadFundido * Time.deltaTime);
        AplicarOpacidad(opacidad);
    }

    void OnDisable()
    {
        opacidad = 0f;
        AplicarOpacidad(0f);
    }

    VientoCiclico3D BuscarZonaCercana()
    {
        VientoCiclico3D mejor = null;
        float mejorDistancia = float.MaxValue;
        foreach (VientoCiclico3D zona in FindObjectsByType<VientoCiclico3D>(FindObjectsSortMode.None))
        {
            float d = Vector3.Distance(zona.transform.position, transform.position);
            if (d < mejorDistancia) { mejorDistancia = d; mejor = zona; }
        }
        return mejor;
    }

    void AplicarOpacidad(float valor)
    {
        if (rend == null) return;
        rend.GetPropertyBlock(bloque);
        bloque.SetFloat(idOpacidad, valor);
        rend.SetPropertyBlock(bloque);
    }
}
