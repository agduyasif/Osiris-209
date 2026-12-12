using UnityEngine;
using UnityEngine.SceneManagement;
public class Explosive : MonoBehaviour
{
    float time;
    [SerializeField] GameObject efectoExpl;
    [SerializeField] MeshRenderer granademesh;
    Rigidbody rb;
    float force = 5;
    float expTime = 8;

    // Cata (Efectos Nivel 1): radio solo para romper paredes. El radio contra el jugador sigue siendo 2 m.
    [SerializeField] float radioPared = 9.5f;

    [Header("Sonido")]
    [SerializeField] private AudioClip explSound;
    private bool hasExpl = false;

    BombPool pool;

    public void SetPool(BombPool _pool)
    {
        pool = _pool;
    }
    private void OnEnable()
    {
        time = 0;
        hasExpl = false;
        granademesh.enabled = true;
        efectoExpl.SetActive(false);

        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        rb.AddForce(transform.forward * force, ForceMode.Impulse);
    }
 

    private void Update()
    {
        time += Time.deltaTime;

        if (time > expTime)
        {
            if (!hasExpl)
            {
                if (explSound != null)
                {
                    AudioSource.PlayClipAtPoint(explSound, transform.position);
                }
                hasExpl = true; 
            }

            Collider[] objs = Physics.OverlapSphere(transform.position, 2);

            efectoExpl.SetActive(true);
            granademesh.enabled = false;
            foreach (var item in objs)
            {
                if (item.TryGetComponent<Player>(out var player))
                {
                    ResetScene.Reset();
                }
            }

            // Paredes: radio propio (radioPared). El efecto sale en el punto de la pared más cercano a la bomba.
            foreach (var item in Physics.OverlapSphere(transform.position, radioPared))
            {
                if (item.TryGetComponent<Wall>(out var wall))
                {
                    wall.romperPorBomba(PuntoMasCercano(item, transform.position));
                }
            }
            if (time > expTime + 1) { pool.ReturnBomb(gameObject); }
        }
    }

    // ClosestPoint no funciona con Mesh Collider no convexo (como el de la pared): ahí se usa el borde de sus bounds.
    static Vector3 PuntoMasCercano(Collider col, Vector3 punto)
    {
        if (col is MeshCollider mesh && !mesh.convex) return col.ClosestPointOnBounds(punto);
        return col.ClosestPoint(punto);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 2);
    }
}
