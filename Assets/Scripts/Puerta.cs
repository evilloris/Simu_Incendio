using UnityEngine;

public class Puerta : MonoBehaviour, IInteractuable
{
    [Header("Configuracion")]
    [SerializeField] Transform puerta;
    [SerializeField] float anguloApertura = 90f;
    [SerializeField] float velocidad = 3f;
    [SerializeField] bool abierta = false;

    Quaternion rotacionCerrada;
    Quaternion rotacionAbierta;

    void Awake()
    {
        if (!puerta) puerta = transform;
        rotacionCerrada = puerta.localRotation;
        rotacionAbierta = rotacionCerrada * Quaternion.Euler(0, anguloApertura, 0);
        puerta.localRotation = abierta ? rotacionAbierta : rotacionCerrada;
    }

    public void Interactuar(InteraccionJugador jugador)
    {
        abierta = !abierta;
    }

    void Update()
    {
        Quaternion destino = abierta ? rotacionAbierta : rotacionCerrada;
        puerta.localRotation = Quaternion.RotateTowards(puerta.localRotation, destino, velocidad * 90f * Time.deltaTime);
    }
}
