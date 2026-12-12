using UnityEngine;
using System.Collections;
public class PropagacionIncendio : MonoBehaviour {
 [SerializeField] Fuego[] focos; [SerializeField] float intervalo=25; bool iniciado;
 public void Activar(){if(!iniciado){iniciado=true;StartCoroutine(Propagar());}}
 IEnumerator Propagar(){foreach(Fuego f in focos){yield return new WaitForSeconds(intervalo);if(f)f.Encender();}}
}