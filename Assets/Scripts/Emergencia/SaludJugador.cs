using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
 
// La vida del jugador. Si toca el fuego se prende: pierde vida poco a poco,
// la pantalla se pone roja y ve llamas. Si la vida llega a 0, pierde.
public class SaludJugador : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] float vidaMaxima = 100f;
    [SerializeField] float danoPorSegundo = 20f;
    [SerializeField] float segundosEnLlamas = 2f;   // sigue ardiendo un rato después de salir del fuego
 
    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controlador;
    [SerializeField] Slider barraVida;
    [SerializeField] Image pantallaRoja;
    [SerializeField] ParticleSystem llamasEnVista;
    [SerializeField] AudioSource sonidoQuemadura;
    [SerializeField] GameObject mensajeFinal;
 
    float vida;
    float tiempoEnLlamas;   // segundos que le quedan ardiendo
    bool derrotado;
 
    void Start()
    {
        vida = vidaMaxima;
        if(barraVida) barraVida.maxValue = vidaMaxima;
        if(barraVida) barraVida.value = vida;
        if(mensajeFinal) mensajeFinal.SetActive(false);
    }
 
    // La llama el fuego en cada cuadro mientras el jugador lo toca.
    public void Prender()
    {
        tiempoEnLlamas = segundosEnLlamas;
    }
 
    void Update()
    {
        if (derrotado)
        {
            // Con R se vuelve a cargar la escena desde el principio.
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }
 
        bool ardiendo = tiempoEnLlamas > 0f;
        if (ardiendo)
        {
            tiempoEnLlamas -= Time.deltaTime;
            // Time.deltaTime son los segundos desde el cuadro anterior:
            // multiplicar por él hace que se pierda danoPorSegundo en cada segundo.
            vida -= danoPorSegundo * Time.deltaTime;
            if(barraVida) barraVida.value = vida;
            if (vida <= 0f)
            {
                Perder();
                return;
            }
        }
 
        MostrarQuemadura(ardiendo);
    }
 
    public void RecibirDano(float cantidad) {
        if (derrotado || (ResultadosSimulacro.Instancia != null && ResultadosSimulacro.Instancia.Terminado)) return;
        vida = Mathf.Max(0, vida-cantidad); if(barraVida) barraVida.value = vida;
        if (vida <= 0) Perder();
    }
    public bool Agachado => controlador && controlador.Agachado;
    void MostrarQuemadura(bool ardiendo)
    {
        // Cuanta menos vida, más roja la pantalla. Mientras arde, además titila.
        float alfa = (1f - vida / vidaMaxima) * 0.5f;
        if (ardiendo)
        {
            alfa += 0.15f + Mathf.PingPong(Time.time * 2f, 0.15f);
        }
        if(pantallaRoja){ Color color = pantallaRoja.color;
        color.a = alfa;
        pantallaRoja.color = color; }
 
        // Enciende o apaga las llamas y el sonido solo cuando cambia el estado.
        if (ardiendo && llamasEnVista && !llamasEnVista.isPlaying)
        {
            llamasEnVista.Play();
            if(sonidoQuemadura) sonidoQuemadura.Play();
        }
        else if (!ardiendo && llamasEnVista && llamasEnVista.isPlaying)
        {
            if(llamasEnVista) llamasEnVista.Stop();
            if(sonidoQuemadura) sonidoQuemadura.Stop();
        }
    }
 
    void Perder()
    {
        derrotado = true;
        vida = 0f;
        if(barraVida) barraVida.value = 0f;
        if(controlador) controlador.enabled = false;   // ya no se mueve, y su OnDisable libera el ratón
        if(llamasEnVista) llamasEnVista.Stop();
        if(sonidoQuemadura) sonidoQuemadura.Stop();
        if (ResultadosSimulacro.Instancia != null) ResultadosSimulacro.Instancia.Finalizar(false);
        else if(mensajeFinal) mensajeFinal.SetActive(true);
        Debug.Log("El jugador se quemó.");
    }
}
