using UnityEngine;

// Carga visible de la torreta (Catalina Franchi - Efectos Nivel 1).
// Va en el modelo de la torreta (Rail Canon). Lee cuánto le falta a Enemy para disparar
// y manda ese valor como Carga a SH_Torreta_Carga: el calor sube por el cuerpo de 0 a 1
// y vuelve a 0 en el momento del disparo. Usa MaterialPropertyBlock: los materiales no se modifican.
public class CargaTorreta : MonoBehaviour
{
    [SerializeField] Enemy torreta;   // si queda vacío, lo busca en los padres

    static readonly int idCarga = Shader.PropertyToID("_Carga");
    static readonly int idAlturaMin = Shader.PropertyToID("_AlturaMin");
    static readonly int idAlturaMax = Shader.PropertyToID("_AlturaMax");

    Renderer[] renderers;
    MaterialPropertyBlock bloque;
    float alturaMin, alturaMax = 1f;

    void Awake()
    {
        if (torreta == null) torreta = GetComponentInParent<Enemy>();
        renderers = GetComponentsInChildren<Renderer>();
        bloque = new MaterialPropertyBlock();
        CalcularAlturas();
        Aplicar(0f);
    }

    void Update()
    {
        Aplicar(torreta != null ? torreta.ProgresoCarga : 0f);
    }

    void OnDisable()
    {
        Aplicar(0f);
    }

    // Las mallas del modelo comparten el mismo espacio de objeto, así que sus bounds
    // dan la altura de la base y de la punta que usa el shader (Position Object .y).
    void CalcularAlturas()
    {
        bool primera = true;
        foreach (MeshFilter filtro in GetComponentsInChildren<MeshFilter>())
        {
            if (filtro.sharedMesh == null) continue;
            Bounds b = filtro.sharedMesh.bounds;
            if (primera) { alturaMin = b.min.y; alturaMax = b.max.y; primera = false; }
            else { alturaMin = Mathf.Min(alturaMin, b.min.y); alturaMax = Mathf.Max(alturaMax, b.max.y); }
        }
        if (alturaMax - alturaMin < 0.0001f) alturaMax = alturaMin + 1f;
    }

    void Aplicar(float carga)
    {
        if (renderers == null) return;
        foreach (Renderer r in renderers)
        {
            r.GetPropertyBlock(bloque);
            bloque.SetFloat(idCarga, carga);
            bloque.SetFloat(idAlturaMin, alturaMin);
            bloque.SetFloat(idAlturaMax, alturaMax);
            r.SetPropertyBlock(bloque);
        }
    }
}
