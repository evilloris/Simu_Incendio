
using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractuable
{
    void Interactuar(InteraccionJugador jugador);
}

public class InteraccionJugador : MonoBehaviour
{
    [SerializeField] Camera camara;
    [SerializeField] float alcance = 3f;
    [SerializeField] LayerMask capas = ~0;
    [SerializeField] Transform mano;

    Extintor equipo;

    void Awake()
    {
        // Ignorar los colliders del humo.
        capas = capas.value & ~LayerMask.GetMask("Humo");
    }

    public bool Equipar(Extintor e)
    {
        if (equipo || !mano)
            return false;

        equipo = e;

        e.transform.SetParent(mano, false);
        e.transform.localPosition = Vector3.zero;
        e.transform.localRotation = Quaternion.identity;

        return true;
    }

    void Update()
    {
        if (!camara)
            camara = Camera.main;

        if (!camara)
            return;

        if (ResultadosSimulacro.Instancia &&
            ResultadosSimulacro.Instancia.Terminado)
        {
            if (equipo)
                equipo.Usar(camara, false);

            return;
        }

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (Physics.Raycast(
                camara.transform.position,
                camara.transform.forward,
                out RaycastHit hit,
                alcance,
                capas,
                QueryTriggerInteraction.Collide))
            {
                foreach (var m in hit.collider
                    .GetComponentsInParent<MonoBehaviour>())
                {
                    if (m is IInteractuable i)
                    {
                        i.Interactuar(this);
                        break;
                    }
                }
            }
        }

        if (equipo)
        {
            equipo.Usar(
                camara,
                Mouse.current != null &&
                Mouse.current.leftButton.isPressed
            );
        }
    }
}
