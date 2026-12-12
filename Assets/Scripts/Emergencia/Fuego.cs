using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    [Header("Crecimiento del fuego")]
    [SerializeField] bool fuegoGrande;
    [SerializeField] float resistencia = 3f;
    [SerializeField] float segundosParaCrecer = 20f;
    [SerializeField] float escalaMaxima = 2f;

    bool encendido;
    bool grandeInicial;

    float edad;
    float carga;

    Vector3 escala;
    Vector3 escalaLlamas;

    BoxCollider zona;

    public bool Encendido => encendido;
    public bool EsGrande => fuegoGrande;

    void Awake()
    {
        escala = transform.localScale;
        grandeInicial = fuegoGrande;

        zona = GetComponent<BoxCollider>();
        zona.isTrigger = true;

        if (llamas)
        {
            escalaLlamas = llamas.transform.localScale;

            var main = llamas.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            llamas.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (humo)
            humo.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

        if (luz)
            luz.enabled = false;

        if (sonido)
            sonido.Stop();
    }

    public void Encender()
    {
        if (encendido)
            return;

        encendido = true;
        fuegoGrande = grandeInicial;

        edad = 0f;
        carga = 0f;

        transform.localScale = fuegoGrande
            ? escala * escalaMaxima
            : escala;

        if (llamas)
        {
            llamas.transform.localScale = escalaLlamas;
            llamas.Play();
        }

        if (humo)
            humo.Play();

        if (luz)
            luz.enabled = true;

        if (sonido)
            sonido.Play();
    }

    public void Rociar(float cantidad)
    {
        if (!encendido)
            return;

        if (fuegoGrande)
        {
            Debug.Log("[EXTINTOR] Fuego demasiado grande. No se puede apagar.");
            return;
        }

        if (cantidad <= 0f)
            return;

        carga += cantidad;

        Debug.Log("[EXTINTOR] Apagando fuego pequeno.");

        ActualizarTamanoLlamas();

        if (carga >= resistencia)
        {
            Apagar();

            Debug.Log("[EXTINTOR] FUEGO APAGADO EXITOSAMENTE.");
        }
    }

    void ActualizarTamanoLlamas()
    {
        if (!llamas)
            return;

        float progresoExtincion = Mathf.Clamp01(
            carga / Mathf.Max(0.01f, resistencia)
        );

        float reduccion = Mathf.Lerp(
            1f,
            0.05f,
            progresoExtincion
        );

        // Reducir solamente las llamas.
        // No reducir el collider ni el humo.
        llamas.transform.localScale =
            escalaLlamas * reduccion;
    }

    void Apagar()
    {
        encendido = false;

        if (llamas)
            llamas.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

        if (humo)
            humo.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

        if (luz)
            luz.enabled = false;

        if (sonido)
            sonido.Stop();
    }

    void Update()
    {
        if (!encendido)
            return;

        // Crecimiento del fuego.
        if (!fuegoGrande)
        {
            edad += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                edad / Mathf.Max(0.01f, segundosParaCrecer)
            );

            transform.localScale = escala *
                Mathf.Lerp(1f, escalaMaxima, progreso);

            if (edad >= segundosParaCrecer)
            {
                fuegoGrande = true;

                transform.localScale =
                    escala * escalaMaxima;

                if (llamas)
                    llamas.transform.localScale = escalaLlamas;
            }
        }

        // Parpadeo de la luz.
        float ruido = Mathf.PerlinNoise(
            Time.time * velocidadParpadeo, 0f
        );

        if (luz)
        {
            luz.intensity = intensidadLuz *
                (0.6f + 0.4f * ruido);
        }
    }

    void FixedUpdate()
    {
        if (!encendido)
            return;

        DetectarJugador();
    }

    void DetectarJugador()
    {
        Vector3 centro =
            zona.transform.TransformPoint(zona.center);

        Vector3 escalaReal = zona.transform.lossyScale;

        escalaReal = new Vector3(
            Mathf.Abs(escalaReal.x),
            Mathf.Abs(escalaReal.y),
            Mathf.Abs(escalaReal.z)
        );

        Vector3 mitad = Vector3.Scale(
            zona.size * 0.5f,
            escalaReal
        );

        Collider[] impactos = Physics.OverlapBox(
            centro,
            mitad,
            zona.transform.rotation,
            ~0,
            QueryTriggerInteraction.Collide
        );

        foreach (Collider impacto in impactos)
        {
            SaludJugador jugador =
                impacto.GetComponentInParent<SaludJugador>();

            if (!jugador)
                continue;

            jugador.Prender();

            Debug.Log("[FUEGO] Jugador detectado.");

            break;
        }
    }
}