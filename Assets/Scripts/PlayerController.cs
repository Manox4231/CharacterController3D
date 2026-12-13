using System.ComponentModel.Design;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform pivoteCamara;
    [SerializeField] private Camera camara;
    [SerializeField] private GameObject modelo;
    private CharacterController controlador;
    private PlayerInput input;
    private InputAction mover;
    private InputAction saltar;
    private InputAction mirar;
    private InputAction apuntar;
    private InputAction cambiarVista;

    [Header("Movimiento")]
    [SerializeField] private float velocidad;
    [SerializeField] private float velocidadCamara;
    [SerializeField] private float alturaSalto = 1.5f;
    [SerializeField] private float gravedad = -20f;
    public float velocidadVertical;
    public float inclinacion;

    [Header("Camara")]
    [SerializeField] private Vector3 posicionTercera = new Vector3 (0.65f, 0.15f, -3f);
    [SerializeField] private Vector3 posicionApuntado = new Vector3 (0.55f, 0.1f, -1.7f);
    [SerializeField] private float suavizado = 10f;
    [SerializeField] public bool firstPerson;
    
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = GetComponent<PlayerInput>();
        controlador = GetComponent<CharacterController>();

        mover=input.actions["Move"];
        saltar=input.actions["Jump"];
        mirar=input.actions["Look"];
        apuntar=input.actions["Point"];
        cambiarVista=input.actions["ChangeView"];

        //Blockeamos el Cursor y lo ocultamos
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        firstPerson=!firstPerson;
        modelo.SetActive(!firstPerson);
    }

    // Update is called once per frame
    void Update()
    {
        if (cambiarVista.WasPressedThisFrame())
        {
            firstPerson=!firstPerson;
            modelo.SetActive(!firstPerson);
        }
        GirarCamara();
        MoverPersonaje();
        ActualizarCamara();
    }

    void GirarCamara()
    {
        //1.-Obter el valor del delta del raton
        Vector2 deltaMouse = mirar.ReadValue<Vector2>();
        //2.-Rotamos el game object en el eje Y
        transform.Rotate(Vector3.up * deltaMouse.x * velocidadCamara * Time.deltaTime);
        //3.-Sacamos la inclinacion de la camara
        inclinacion -= deltaMouse.y * velocidadCamara * Time.deltaTime;
        //4.-Limitamos la inclinacion de la camara para que no pase de ciertos limites
        inclinacion = Mathf.Clamp(inclinacion, -60f, 60f);

        pivoteCamara.localRotation= Quaternion.Euler(inclinacion, 0, 0);
    }
    void MoverPersonaje()
    {
        //1.-Leer el input
        Vector2 entrada = mover.ReadValue<Vector2>();

        //2.-Calcular direccion
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3.ClampMagnitude(direccion,1f);
        
        //Gestionar la velocidad en Y
        if (controlador.isGrounded && saltar.WasPressedThisFrame())
        {
            velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }
        velocidadVertical += gravedad*Time.deltaTime;
        
        //3.-Calcular vector movimiento final
        Vector3 desplazamiento = direccion*velocidad;
        desplazamiento.y = velocidadVertical;

        //4.-Mover el personaje
        controlador.Move(desplazamiento*Time.deltaTime);

    }
    void ActualizarCamara()
    {
        //1.-Destino de la camara
        Vector3 destino=Vector3.zero;
        if (!firstPerson)
        {
            destino=posicionTercera;
        }
        
        camara.transform.localPosition=Vector3.Lerp(camara.transform.localPosition, destino, suavizado * Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Cube")
        {
            Destroy(hit.gameObject);
        }
    }
}
