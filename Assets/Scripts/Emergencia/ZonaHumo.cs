using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZonaHumo : MonoBehaviour
{
    [SerializeField] Fuego foco;
    [SerializeField] float danoDePie = 8f;
    [SerializeField] float danoAgachado = 2f;

    BoxCollider zona;

    void Awake()
    {
        zona = GetComponent<BoxCollider>();
        zona.isTrigger = true;

        if (!foco)
            foco = GetComponentInParent<Fuego>();
    }

    void FixedUpdate()
    {
        if (!foco || !foco.Encendido)
            return;

        Vector3 centro =
            zona.transform.TransformPoint(zona.center);

        Vector3 escala = zona.transform.lossyScale;

        escala = new Vector3(
            Mathf.Abs(escala.x),
            Mathf.Abs(escala.y),
            Mathf.Abs(escala.z)
        );

        Vector3 mitad = Vector3.Scale(
            zona.size * 0.5f,
            escala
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

            float dano = jugador.Agachado
                ? danoAgachado
                : danoDePie;

            jugador.RecibirDano(
                dano * Time.fixedDeltaTime
            );

            if (jugador.Agachado)
                Debug.Log("[HUMO] Jugador agachado.");
            else
                Debug.Log("[HUMO] Jugador de pie.");

            break;
        }
    }
}