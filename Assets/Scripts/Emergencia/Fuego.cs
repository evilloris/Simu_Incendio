
using UnityEngine;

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

    SaludJugador jugadorDentro;

    public bool Encendido => encendido;
    public bool EsGrande => fuegoGrande;

    void Awake()
    {
        escala = transform.localScale;
        grandeInicial = fuegoGrande;

        if (luz) luz.enabled = false;

        if (llamas)
            llamas.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

        if (humo)
            humo.Stop(true,
                ParticleSystemStopBehavior.StopEmittingAndClear);

        if (sonido) sonido.Stop();
    }

    public void Encender()
    {
        if (encendido) return;

        encendido = true;
        fuegoGrande = grandeInicial;

        edad = 0;
        carga = 0;

        transform.localScale = fuegoGrande
            ? escala * escalaMaxima
            : escala;

        if (llamas) llamas.Play();
        if (humo) humo.Play();
        if (luz) luz.enabled = true;
        if (sonido) sonido.Play();
    }

    public void Rociar(float cantidad)
    {
        if (!encendido)
        {
            Debug.Log("[FUEGO] Ya esta apagado: " + gameObject.name);
            return;
        }

        if (fuegoGrande)
        {
            Debug.LogWarning("[FUEGO] Es demasiado grande: "
                + gameObject.name);
            return;
        }

        carga += cantidad;

        Debug.Log("[FUEGO] " + gameObject.name
            + " | Progreso: "
            + carga.ToString("F2") + " / " + resistencia
            + " | Tiempo encendido: "
            + edad.ToString("F2") + " segundos");

        if (carga >= resistencia)
        {
            Apagar();

            Debug.Log("[FUEGO] APAGADO EXITOSAMENTE: "
                + gameObject.name);
        }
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

        if (luz) luz.enabled = false;
        if (sonido) sonido.Stop();
    }

    void Update()
    {
        if (!encendido) return;

        // Solo crecen los fuegos pequeños.
        if (!fuegoGrande)
        {
            edad += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                edad / Mathf.Max(0.01f, segundosParaCrecer));

            transform.localScale = escala *
                Mathf.Lerp(1f, escalaMaxima, progreso);

            // Después de 20 segundos se vuelve
            // un fuego grande e imposible de apagar.
            if (edad >= segundosParaCrecer)
            {
                fuegoGrande = true;
                transform.localScale = escala * escalaMaxima;

                Debug.Log(gameObject.name +
                    " se ha convertido en un fuego grande.");
            }
        }

        float ruido = Mathf.PerlinNoise(
            Time.time * velocidadParpadeo, 0f);

        if (luz)
            luz.intensity = intensidadLuz *
                (0.6f + 0.4f * ruido);

        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }

    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud =
            otro.GetComponentInParent<SaludJugador>();

        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponentInParent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}
