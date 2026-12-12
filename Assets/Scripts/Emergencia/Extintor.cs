using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Extintor : MonoBehaviour, IInteractuable
{
    [Header("Extintor")]
    [SerializeField] ParticleSystem chorro;
    [SerializeField] float carga = 15f;
    [SerializeField] float alcance = 5f;
    [SerializeField] float radioDisparo = 0.5f;
    [SerializeField] LayerMask capas = ~0;

    [Header("Recarga")]
    [SerializeField] float segundosRecarga = 5f;

    [Header("Interfaz")]
    [SerializeField] TMP_Text textoCarga;
    [SerializeField] Slider barraCarga;

    float capacidad, restanteRecarga;
    bool equipado, recargando;

    public float Porcentaje =>
        100f * carga / Mathf.Max(0.01f, capacidad);

    void Awake()
    {
        capacidad = Mathf.Max(0.01f, carga);
        carga = capacidad;

        capas = capas.value & ~LayerMask.GetMask("Humo");

        if (chorro)
        {
            chorro.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        if (textoCarga)
            textoCarga.gameObject.SetActive(false);

        if (barraCarga)
            barraCarga.gameObject.SetActive(false);
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (!jugador.Equipar(this))
            return;

        equipado = true;

        foreach (Rigidbody rb in
            GetComponentsInChildren<Rigidbody>(true))
        {
            rb.useGravity = false;
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }

        foreach (Collider c in
            GetComponentsInChildren<Collider>(true))
        {
            c.enabled = false;
        }

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        if (textoCarga)
            textoCarga.gameObject.SetActive(true);

        if (barraCarga)
            barraCarga.gameObject.SetActive(true);

        ActualizarHUD();
    }

    void Update()
    {
        if (!equipado)
            return;

        if (ResultadosSimulacro.Instancia &&
            ResultadosSimulacro.Instancia.Terminado)
        {
            if (textoCarga)
                textoCarga.gameObject.SetActive(false);

            if (barraCarga)
                barraCarga.gameObject.SetActive(false);

            return;
        }

        if (recargando)
        {
            restanteRecarga -= Time.deltaTime;

            if (restanteRecarga <= 0f)
            {
                carga = capacidad;
                recargando = false;
            }
        }

        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        if (textoCarga)
        {
            if (recargando)
            {
                textoCarga.text =
                    "<color=#FF5555>EXTINTOR: 0%</color>\n" +
                    "<color=#FFFF55>Recargando... " +
                    Mathf.CeilToInt(restanteRecarga) +
                    "s</color>";
            }
            else
            {
                string color = Porcentaje > 50f
                    ? "#65E69A"
                    : Porcentaje > 20f
                        ? "#FFFF55"
                        : "#FF5555";

                textoCarga.text =
                    $"EXTINTOR: <color={color}>" +
                    $"{Mathf.CeilToInt(Porcentaje)}%</color>";
            }
        }

        if (barraCarga)
        {
            barraCarga.minValue = 0;
            barraCarga.maxValue = 100;
            barraCarga.value = Porcentaje;
        }
    }

    public void Usar(Camera camara, bool pulsado)
    {
        bool activo =
            equipado &&
            pulsado &&
            !recargando &&
            carga > 0f &&
            camara;

        if (chorro)
        {
            if (activo)
            {
                if (!chorro.isEmitting)
                {
                    chorro.Clear(true);
                    chorro.Play(true);
                }
            }
            else
            {
                chorro.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }

        if (!activo)
            return;

        float dosis = Mathf.Min(carga, Time.deltaTime);
        carga -= dosis;

        Vector3 origen = camara.transform.position;
        Vector3 direccion = camara.transform.forward;

        // Raycast directo
        if (!Aplicar(
            Physics.RaycastAll(
                origen,
                direccion,
                alcance,
                capas,
                QueryTriggerInteraction.Collide
            ),
            dosis))
        {
            // Deteccion con area ampliada
            Aplicar(
                Physics.SphereCastAll(
                    origen,
                    Mathf.Max(0.01f, radioDisparo),
                    direccion,
                    alcance,
                    capas,
                    QueryTriggerInteraction.Collide
                ),
                dosis
            );
        }

        if (carga <= 0f)
        {
            carga = 0f;
            recargando = true;
            restanteRecarga = segundosRecarga;

            if (chorro)
                chorro.Stop();
        }

        ActualizarHUD();
    }

    bool Aplicar(RaycastHit[] impactos, float dosis)
    {
        System.Array.Sort(
            impactos,
            (a, b) => a.distance.CompareTo(b.distance)
        );

        foreach (var hit in impactos)
        {
            if (hit.collider.GetComponentInParent<SaludJugador>() ||
                hit.collider.GetComponentInParent<ZonaHumo>())
            {
                continue;
            }

            Fuego fuego =
                hit.collider.GetComponentInParent<Fuego>();

            if (fuego && fuego.Encendido)
            {
                fuego.Rociar(dosis);
                return true;
            }

            if (!hit.collider.isTrigger)
                return false;
        }

        return false;
    }
}