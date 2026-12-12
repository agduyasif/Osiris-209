using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

// Efecto complejo "Explosión de la pared" (Catalina Franchi - Efectos Nivel 1).
// Secuencia cuando una bomba explota al lado de la pared:
//   1) Grietas: Daño sube de 0 a 1 (SH_Pared_Destructible).
//   2) Explosión: en el punto del impacto se dispara VFX_ExplosionPared (ráfaga de escombros)
//      y OndaChoque.Lanzar (anillo de distorsión en pantalla); al mismo tiempo empieza la disolución.
//   3) Disolución: Disolver sube de 0 a 1; a la mitad se apaga el collider y se abre el camino.
//   4) Al terminar, la pared se destruye igual que antes (Wall.destroyWall).
// Los valores se cambian con un MaterialPropertyBlock: el material (asset) nunca se modifica,
// así que al morir/recargar la escena la pared vuelve sola a Daño = 0 y Disolver = 0.
// El objeto del VFX es hermano de la pared (hijo de Paredes), no hijo: así sigue vivo cuando la pared se destruye.
public class ExplosionPared : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Renderer rendererPared;      // malla visible (broken_wall/default)
    [SerializeField] Collider[] collidersPared;   // colliders que bloquean el paso
    [SerializeField] VisualEffect vfxExplosion;   // VFX_ExplosionPared (hijo de Paredes)
    [SerializeField] OndaChoque ondaChoque;       // post proceso SH_PP_OndaChoque

    [Header("Tiempos (segundos)")]
    [SerializeField] float duracionGrietas = 0.6f;
    [SerializeField] float duracionDisolver = 1.2f;
    [SerializeField, Range(0f, 1f)] float disolverQueApagaCollider = 0.5f;

    static readonly int idDano = Shader.PropertyToID("_Dano");
    static readonly int idDisolver = Shader.PropertyToID("_Disolver");

    MaterialPropertyBlock bloque;
    bool rompiendo;

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        AplicarValores(0f, 0f);   // estado de reposo
    }

    void OnDisable()
    {
        AplicarValores(0f, 0f);
    }

    // Lo llama Wall.romperPorBomba. Una sola bomba alcanza (igual que antes): las siguientes llamadas se ignoran.
    public void Romper(Vector3 puntoImpacto)
    {
        if (rompiendo) return;
        rompiendo = true;
        StartCoroutine(Secuencia(puntoImpacto));
    }

    // Para probar en Play sin esperar una bomba: clic derecho en el componente > "Probar explosión".
    [ContextMenu("Probar explosión")]
    void ProbarExplosion()
    {
        if (Application.isPlaying) Romper(transform.position);
    }

    IEnumerator Secuencia(Vector3 puntoImpacto)
    {
        // 1) Grietas
        for (float t = 0f; t < duracionGrietas; t += Time.deltaTime)
        {
            AplicarValores(Mathf.SmoothStep(0f, 1f, t / duracionGrietas), 0f);
            yield return null;
        }
        AplicarValores(1f, 0f);

        // 2) Explosión: escombros en el punto del impacto + onda de choque en pantalla
        if (vfxExplosion != null)
        {
            vfxExplosion.transform.position = puntoImpacto;
            vfxExplosion.SendEvent("OnPlay");
        }
        if (ondaChoque != null) ondaChoque.Lanzar(puntoImpacto);

        // 3) Disolución
        bool colliderApagado = false;
        for (float t = 0f; t < duracionDisolver; t += Time.deltaTime)
        {
            float disolver = t / duracionDisolver;
            AplicarValores(1f, disolver);
            if (!colliderApagado && disolver >= disolverQueApagaCollider)
            {
                ApagarColliders();
                colliderApagado = true;
            }
            yield return null;
        }
        ApagarColliders();

        // 4) Fin: mismo resultado que el juego original
        Destroy(gameObject);
    }

    void ApagarColliders()
    {
        foreach (Collider c in collidersPared)
            if (c != null) c.enabled = false;
    }

    void AplicarValores(float dano, float disolver)
    {
        if (rendererPared == null) return;
        if (bloque == null) bloque = new MaterialPropertyBlock();
        rendererPared.GetPropertyBlock(bloque);
        bloque.SetFloat(idDano, dano);
        bloque.SetFloat(idDisolver, disolver);
        rendererPared.SetPropertyBlock(bloque);
    }
}
