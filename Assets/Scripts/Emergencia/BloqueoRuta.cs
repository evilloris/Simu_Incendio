
using UnityEngine;

public class BloqueoRuta : MonoBehaviour
{
    [SerializeField] GameObject obstaculo;
    [SerializeField] float demora = 15f;
    [SerializeField] SenalSalida senal;

    bool activado;

    void Awake()
    {
        if (obstaculo)
            obstaculo.SetActive(false);
    }

    public void Activar()
    {
        if (activado) return;

        activado = true;
        Invoke(nameof(Bloquear), demora);
    }

    void Bloquear()
    {
        if (obstaculo)
            obstaculo.SetActive(true);

        if (senal)
            senal.Bloquear();

        Debug.Log("[BLOQUEO] Ruta bloqueada");
    }
}
