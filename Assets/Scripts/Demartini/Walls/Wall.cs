using UnityEngine;

public class Wall : MonoBehaviour
{
    public void destroyWall() {  Destroy(gameObject); }

    // Cata (Efectos Nivel 1): la bomba llama a esto. Si la pared tiene ExplosionPared se rompe con el efecto;
    // si no (otros niveles), se destruye como siempre. El checkpoint sigue usando destroyWall (instantáneo).
    public void romperPorBomba(Vector3 puntoImpacto)
    {
        ExplosionPared efecto = GetComponentInParent<ExplosionPared>();
        if (efecto != null) efecto.Romper(puntoImpacto);
        else destroyWall();
    }
}
