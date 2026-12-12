
using UnityEngine;

public class SenalSalida : MonoBehaviour
{
    [SerializeField] Renderer cartel;

    Material material;

    void Awake()
    {
        if (!cartel)
            cartel = GetComponent<Renderer>();

        if (cartel)
            material = cartel.material;

        CambiarEstado(0);
    }

    public void Activar()
    {
        CambiarEstado(1);
    }

    public void Bloquear()
    {
        CambiarEstado(2);
    }

    public void CambiarEstado(float estado)
    {
        if (material)
            material.SetFloat("_Estado", estado);
    }
}
