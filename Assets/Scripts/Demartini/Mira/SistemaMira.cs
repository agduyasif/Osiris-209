using UnityEngine;
using UnityEngine.UI;
public class SistemaMira : MonoBehaviour
{
    [SerializeField] Camera Mcamera;
    [SerializeField] Image nothing;
    [SerializeField] Image CanGrab;
    [SerializeField] Image CanGrapple;

    /*public SistemaMira(Camera camera, Image _nothing, Image _CanGrab, Image _CanGrapple)
    {
        Mcamera = camera;
        nothing = _nothing;
        CanGrab = _CanGrab;
        CanGrapple = _CanGrapple;
    }*/
    public static SistemaMira Instance { get; private set; }
    public Vector3 AimPoint {  get; private set; }
    public Rigidbody AimRb { get; private set; }
    public bool IsGrappable { get; private set; }
    public Color AimColor { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
    void Update()
    {
        Ray rayo = Mcamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));


        if (Physics.Raycast(rayo, out RaycastHit hit, 100))
        {
            AimPoint = hit.point;
            Renderer rend = hit.collider.GetComponent<Renderer>();
            // Solo lee el color si el material tiene color principal (_Color o una propiedad marcada como Main Color);
            // si no, Material.color tira un error en consola cada frame (por ejemplo con el shader Rock).
            if (rend != null && TieneColorPrincipal(rend.sharedMaterial))
            {
                AimColor = rend.sharedMaterial.color;
            }

            if (hit.collider.gameObject.layer == 7)
            {
                AimRb = null;
                IsGrappable = true;

                CanGrab.enabled = false;
                nothing.enabled = false;
                CanGrapple.enabled = true;
            }
            else if (hit.rigidbody != null)
            {
                AimRb = hit.rigidbody;
                IsGrappable = false;

                CanGrab.enabled = true;
                nothing.enabled = false;
                CanGrapple.enabled = false;
            }
            else
            {
                AimRb = null;
                IsGrappable = false;

                CanGrab.enabled = false;
                nothing.enabled = true;
                CanGrapple.enabled = false;
            }

        }
        else
        {
            AimPoint = rayo.GetPoint(100);
            AimRb = null;
            IsGrappable = false;

            CanGrab.enabled = false;
            nothing.enabled = true;
            CanGrapple.enabled = false;
        }
    }

    // Material.color devuelve _Color o la propiedad marcada como Main Color del shader.
    static bool TieneColorPrincipal(Material mat)
    {
        if (mat == null) return false;
        if (mat.HasProperty("_Color")) return true;
        Shader shader = mat.shader;
        for (int i = 0; i < shader.GetPropertyCount(); i++)
            if ((shader.GetPropertyFlags(i) & UnityEngine.Rendering.ShaderPropertyFlags.MainColor) != 0)
                return true;
        return false;
    }
}
