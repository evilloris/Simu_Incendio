using System;
using UnityEngine;

public class LucesAlarma : MonoBehaviour
{
    [SerializeField] Light[] luces;
    [SerializeField] Light sol;
    [SerializeField] float intensidadMaxima = 4f;
    [SerializeField] float velocidad = 2f;
    [SerializeField] float intendidadSolEmergencia = 0.4f;
    [SerializeField] float intensidadCieloEmergencia = 0.3f;

    [SerializeField] Light[] lucesNormales;
    [SerializeField] GameObject grupoLucesNormales;
    [SerializeField] GameObject grupoLucesEmergencia;
    bool activas;

    void Awake()
    {
        if (grupoLucesNormales) grupoLucesNormales.SetActive(true);
        if (grupoLucesEmergencia) grupoLucesEmergencia.SetActive(false);
        foreach (Light luz in luces)
        {
            if(luz) luz.enabled = false;
        }
    }

    public void Activar()
    {
        if (activas) return;
        activas = true;
        if (grupoLucesNormales) grupoLucesNormales.SetActive(false);
        if (grupoLucesEmergencia) grupoLucesEmergencia.SetActive(true);
        foreach (Light l in lucesNormales) if (l) l.enabled = false;
        if(sol) sol.intensity = intendidadSolEmergencia;

        RenderSettings.ambientIntensity = intensidadCieloEmergencia;
        DynamicGI.UpdateEnvironment();

        foreach (Light luz in luces)
        {
            if(luz) luz.enabled = true;
        }
    }

    void Update()
    {
        if (!activas && GestorEmergencia.Instancia && GestorEmergencia.Instancia.Activa) Activar();
        if (!activas)
        {
            return;
        }

        float latido = Mathf.PingPong(Time.time * velocidad, 1f);
        foreach (Light luz in luces)
        {
            if(luz) luz.intensity = Mathf.Lerp(intensidadMaxima * 0.35f, intensidadMaxima, latido);
        }
    }
}
