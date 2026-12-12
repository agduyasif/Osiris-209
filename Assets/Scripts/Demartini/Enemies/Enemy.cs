using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] Transform player;
    float timer;
    [SerializeField] Transform spawnGranade;
    [SerializeField] float range = 10;
    [SerializeField] BombFactory factory;

    // Cata (Efectos Nivel 1): solo lectura. 0 justo después de disparar, 1 cuando ya puede volver a disparar (timer = 8 s).
    // Lo usa CargaTorreta para el brillo; no cambia el ritmo de disparo.
    public float ProgresoCarga => Mathf.Clamp01(timer / 8f);

    private void Update()
    {
        timer += Time.deltaTime;
        transform.LookAt(player.position);
        transform.localEulerAngles = new Vector3 (0, transform.localEulerAngles.y, 0);


        if (Vector3.Distance(transform.position, player.position) < range)
        {
            if (timer > 8) 
            {
                factory.create(spawnGranade.position, spawnGranade.rotation);
                timer = 0;
            }
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
