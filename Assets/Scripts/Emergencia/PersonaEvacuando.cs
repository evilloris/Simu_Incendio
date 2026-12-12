
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PersonaEvacuando : MonoBehaviour, IInteractuable
{
    [Header("Referencias")]
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] Transform puntosRecorrido;

    [Header("Movimiento")]
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3;

    [Header("Estado de la persona")]
    [SerializeField] bool herida;
    [SerializeField] bool desorientada;

    public bool Herida => herida;
    public bool Desorientada => desorientada;
    public bool NecesitaAyuda => herida || desorientada;

    [Header("Seguimiento")]
    [SerializeField] float distanciaSeguimiento = 2f;

    [Header("Puntuacion")]
    [SerializeField] int puntuacion = 30;
    [SerializeField] bool ingenieroEspecial;

    [Header("Colores")]
    [SerializeField] Color color30 = Color.green;
    [SerializeField] Color color50 = Color.yellow;
    [SerializeField] Color colorIngeniero = new Color(0.7f, 0.2f, 1f);

    public int Puntuacion => puntuacion;
    public bool EsIngeniero => ingenieroEspecial;

    NavMeshAgent agente;
    Vector3 positionCuerpo;
    Transform guia;
    Transform[] recorrido;
    Renderer[] renderizadores;

    int indice = -1;
    bool emergencia;
    bool llegada;
    float siguiente;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();

        if (cuerpo)
        {
            positionCuerpo = cuerpo.localPosition;
        }

        // Obtener renderizadores del NPC
        renderizadores = GetComponentsInChildren<Renderer>();

        // Asignar puntuacion y color
        if (ingenieroEspecial)
        {
            puntuacion = 100;
            CambiarColor(colorIngeniero);
        }
        else
        {
            if (puntuacion != 30 && puntuacion != 50)
                puntuacion = 30;

            CambiarColor(
                puntuacion == 30 ? color30 : color50
            );
        }

        // Velocidad aleatoria
        agente.autoRepath = true;
        agente.speed *= Random.Range(0.75f, 1.25f);

        // Obtener automaticamente los hijos
        if (puntosRecorrido != null)
        {
            recorrido = new Transform[puntosRecorrido.childCount];

            for (int i = 0; i < recorrido.Length; i++)
            {
                recorrido[i] = puntosRecorrido.GetChild(i);
            }
        }
        else
        {
            recorrido = new Transform[0];
        }
    }

    void CambiarColor(Color color)
    {
        foreach (Renderer r in renderizadores)
        {
            foreach (Material m in r.materials)
            {
                if (m.HasProperty("_BaseColor"))
                    m.SetColor("_BaseColor", color);
                else if (m.HasProperty("_Color"))
                    m.SetColor("_Color", color);
            }
        }
    }

    public void Evacuar()
    {
        emergencia = true;
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        if (emergencia && !llegada &&
            (herida || desorientada))
        {
            guia = jugador.transform;
            siguiente = 0f;
        }
    }

    void Update()
    {
        if (!agente.isOnNavMesh || llegada)
        {
            return;
        }

        // Detectar alarma
        if (GestorEmergencia.Instancia &&
            GestorEmergencia.Instancia.Activa)
        {
            emergencia = true;
        }

        // Esperar ayuda
        if (emergencia && (herida || desorientada) && !guia)
        {
            agente.isStopped = true;
            return;
        }

        // Comprobar llegada al punto de encuentro
        if (emergencia && puntoEncuentro &&
            Vector3.Distance(
                transform.position,
                puntoEncuentro.position
            ) < 2f)
        {
            llegada = true;
            agente.ResetPath();

            if (NecesitaAyuda && guia &&
                ResultadosSimulacro.Instancia)
            {
                ResultadosSimulacro.Instancia.Rescate(this);
            }

            return;
        }

        bool siguiendo = emergencia && guia && puntoEncuentro &&
            Vector3.Distance(
                guia.position,
                puntoEncuentro.position
            ) > 4f;

        if (siguiendo &&
            Vector3.Distance(
                transform.position,
                guia.position
            ) <= distanciaSeguimiento)
        {
            agente.isStopped = true;
            agente.ResetPath();
            siguiente = 0f;
            AnimarCuerpo();
            return;
        }

        agente.isStopped = false;
        agente.stoppingDistance = siguiendo
            ? distanciaSeguimiento
            : 0f;

        // Actualizar destino cada medio segundo
        if (Time.time >= siguiente)
        {
            siguiente = Time.time + 0.5f;

            if (emergencia)
            {
                IrAEvacuacion();
            }
            else if (!herida && recorrido.Length > 0 &&
                     !agente.pathPending &&
                     (!agente.hasPath ||
                      agente.remainingDistance < 0.5f))
            {
                ElegirPuntoAleatorio();
            }
        }

        AnimarCuerpo();
    }

    void ElegirPuntoAleatorio()
    {
        int nuevoIndice;

        // Evitar repetir el mismo punto consecutivamente
        do
        {
            nuevoIndice = Random.Range(0, recorrido.Length);
        }
        while (recorrido.Length > 1 && nuevoIndice == indice);

        indice = nuevoIndice;

        if (recorrido[indice] != null &&
            NavMesh.SamplePosition(
                recorrido[indice].position,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
        {
            agente.SetDestination(hit.position);
        }
    }

    void IrAEvacuacion()
    {
        Transform destino = puntoEncuentro;

        if (guia && puntoEncuentro &&
            Vector3.Distance(
                guia.position,
                puntoEncuentro.position
            ) > 4f)
        {
            destino = guia;
        }

        if (destino &&
            NavMesh.SamplePosition(
                destino.position,
                out NavMeshHit hit,
                2f,
                NavMesh.AllAreas))
        {
            agente.SetDestination(hit.position);
        }
    }

    void AnimarCuerpo()
    {
        if (cuerpo)
        {
            cuerpo.localPosition =
                positionCuerpo +
                Vector3.up *
                Mathf.Abs(
                    Mathf.Sin(
                        Time.time * pasosPorSegundo * Mathf.PI
                    )
                ) *
                alturaRebote *
                agente.velocity.magnitude /
                Mathf.Max(0.1f, agente.speed);
        }
    }
}
