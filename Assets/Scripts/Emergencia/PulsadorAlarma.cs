using UnityEngine;
public class PulsadorAlarma : MonoBehaviour,IInteractuable {
 public void Interactuar(InteraccionJugador jugador){if(ResultadosSimulacro.Instancia)ResultadosSimulacro.Instancia.Alarma();if(GestorEmergencia.Instancia)GestorEmergencia.Instancia.IniciarEmergencia();}
}