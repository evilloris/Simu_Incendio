using System;
using UnityEngine;
using UnityEngine.Events;

public class GestorEmergencia : MonoBehaviour
{

    [SerializeField] bool inicioAutomatico = false;
    [SerializeField] float segundosAntesDeEmpezar = 5f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    public bool Activa { get; private set; }
    public static GestorEmergencia Instancia { get; private set; }
    void Awake() { Instancia = this; }
    void Start()
    {
        if (inicioAutomatico) Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);        
    }

    public void IniciarEmergencia()
    {
        if (Activa) return;
        Activa = true;
        Debug.Log("!Empezo la emergencia!");
        alIniciarEmergencia?.Invoke();
    }
}
