using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador en primera persona con CharacterController e Input Actions.
[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float gravedad = -20f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;
    float alturaOriginal; Vector3 centroOriginal, camaraOriginal;
    public bool Agachado { get; private set; }
    [SerializeField] float velocidadAgachado = 1.6f;
    [SerializeField] LayerMask techo = ~0;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        alturaOriginal = controlador.height; centroOriginal = controlador.center; camaraOriginal = camara.localPosition;
    }

    void OnEnable()
    {
        accionMover.action.Enable();
        accionMirar.action.Enable();
        accionCorrer.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        bool pedir = Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed;
        float h = Mathf.Max(controlador.radius * 2, alturaOriginal * 0.55f);
        if (!pedir && Agachado) {
            Vector3 top = transform.TransformPoint(centroOriginal + Vector3.up * (alturaOriginal/2-controlador.radius));
            foreach (Collider c in Physics.OverlapSphere(top, controlador.radius * 0.95f, techo, QueryTriggerInteraction.Ignore))
                if (!c.transform.IsChildOf(transform)) pedir = true;
        }
        Agachado = pedir;
        controlador.height = pedir ? h : alturaOriginal;
        controlador.center = centroOriginal - Vector3.up * (alturaOriginal-controlador.height)/2;
        camara.localPosition = camaraOriginal - Vector3.up * (alturaOriginal-controlador.height);
        Mirar();
        Mover();
    }

    void Mirar()
    {
        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        // El cuerpo gira a los lados y solo la cámara mira arriba y abajo.
        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);
        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        float velocidad = accionCorrer.action.IsPressed() ? velocidadCorrer : velocidadCaminar;

        // Convierte la tecla pulsada en una dirección según hacia dónde mira el jugador.
        if (Agachado) velocidad = velocidadAgachado;
        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = direccion * velocidad;

        // La gravedad acumula velocidad hacia abajo mientras el jugador no toca el suelo.
        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }
        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    // CharacterController impide mover al jugador directamente: se apaga, se mueve y se enciende.
    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}