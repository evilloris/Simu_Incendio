using UnityEngine;
public class ZonaHumo : MonoBehaviour {
 [SerializeField] Fuego foco; [SerializeField] float danoDePie=8,danoAgachado=2;
 void OnTriggerStay(Collider otro){ if(!foco || !foco.Encendido)return; SaludJugador s=otro.GetComponentInParent<SaludJugador>(); if(s) s.RecibirDano((s.Agachado?danoAgachado:danoDePie)*Time.fixedDeltaTime); }
}