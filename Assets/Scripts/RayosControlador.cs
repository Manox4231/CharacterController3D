using UnityEngine;
using UnityEngine.InputSystem;

public class RayosControlador : MonoBehaviour
{
    [SerializeField] private Transform pivoteCamara;
    [SerializeField] private float alcanceInteraccion;
    [SerializeField] private float alcanceDisparo;
    [SerializeField] private float shootForce;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private bool abierto=false;
    PlayerInput input;
    InputAction disparar;
    InputAction interactuar;

    [Header("Control")]
    [SerializeField] private int numKeys;
    [SerializeField] private GameObject key1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        disparar=input.actions["Shoot"];
        interactuar=input.actions["Interact"];
        key1.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (disparar.WasPressedThisFrame())
        {
            Disparar();
        }
        if (interactuar.WasPressedThisFrame())
        {
            Interact();
        }
    }

    private void Disparar()
    {
        Ray rayo = new Ray(pivoteCamara.position,pivoteCamara.forward);
        Debug.DrawRay(rayo.origin, rayo.direction * alcanceDisparo, Color.red, 2f);

        GameObject bullet = Instantiate(bulletPrefab, pivoteCamara.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody>().AddForce(rayo.direction*shootForce, ForceMode.Impulse);

        RaycastHit hit;
        if (Physics.Raycast(rayo, out hit, alcanceDisparo))
        {
            if (hit.collider.gameObject.tag == "Cube")
            {
                Destroy(hit.collider.gameObject);
                key1.SetActive(true);
            }
        }
    }
    private void Interact()
    {
        Ray rayo = new Ray(pivoteCamara.position,pivoteCamara.forward);
        Debug.DrawRay(rayo.origin, rayo.direction * alcanceInteraccion, Color.red, 2f);
        RaycastHit hit;
        if (Physics.Raycast(rayo, out hit, alcanceInteraccion))
        {
            /*
            if (hit.collider.gameObject.tag == "Cube")
            {
                Destroy(hit.collider.gameObject);
            }
            */
            if (hit.collider.gameObject.tag == "door" && abierto==false && numKeys==3)
            {
                hit.transform.position += new Vector3 (0,0,3);
                abierto=true;
            }
            
            if (hit.collider.gameObject.tag == "Llave")
            {
                hit.collider.gameObject.SetActive(false);
                numKeys+=1;
            }
        }
    }
}
