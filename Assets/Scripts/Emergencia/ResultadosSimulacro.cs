
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ResultadosSimulacro : MonoBehaviour
{
    public static ResultadosSimulacro Instancia { get; private set; }
    public bool Terminado { get; private set; }

    [Header("Interfaz")]
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text texto;
    [SerializeField] TMP_Text hud;

    [Header("Jugador")]
    [SerializeField] ControladorPrimeraPersona jugador;

    [Header("Configuracion")]
    [SerializeField] int objetivo = 3;
    [SerializeField] float tiempoMaximo = 240f;

    [Header("Puntuacion")]
    int puntuacionTotal;

    public int PuntuacionTotal => puntuacionTotal;

    int salvados;
    int total;
    int heridos;
    int desorientados;

    bool contado;
    bool alarma;

    float tiempo;

    public bool RescatesCompletos => salvados >= objetivo;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;

        if (panel)
            panel.SetActive(false);

        if (hud)
            hud.gameObject.SetActive(false);
    }

    public void Rescate(PersonaEvacuando persona)
    {
        if (Terminado || persona == null)
            return;

        salvados++;
        puntuacionTotal += persona.Puntuacion;
    }

    public void Alarma()
    {
        if (Terminado || alarma)
            return;

        alarma = true;

        if (!contado)
        {
            ContarPersonas();
            contado = true;
        }

        if (hud)
            hud.gameObject.SetActive(true);

        ActualizarHUD();
    }

    void Update()
    {
        // Reiniciar con R
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Reiniciar();
            return;
        }

        if (Terminado)
            return;

        // Detectar inicio de emergencia
        if (GestorEmergencia.Instancia &&
            GestorEmergencia.Instancia.Activa &&
            !alarma)
        {
            Alarma();
        }

        if (!alarma)
            return;

        // Confirmar finalizacion con ENTER
        if (Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame))
        {
            if (RescatesCompletos)
            {
                Finalizar(true);
                return;
            }
        }

        // Temporizador
        tiempo += Time.deltaTime;

        if (tiempoMaximo > 0 &&
            tiempo >= tiempoMaximo)
        {
            tiempo = tiempoMaximo;
            Finalizar(false);
            return;
        }

        ActualizarHUD();
    }

    void ContarPersonas()
    {
        heridos = 0;
        desorientados = 0;
        total = 0;

        foreach (var persona in
            FindObjectsOfType<PersonaEvacuando>())
        {
            if (persona.Herida)
                heridos++;

            if (persona.Desorientada)
                desorientados++;

            if (persona.NecesitaAyuda)
                total++;
        }
    }

    void ActualizarHUD()
    {
        if (!hud)
            return;

        int restante = Mathf.CeilToInt(
            Mathf.Max(0, tiempoMaximo - tiempo)
        );

        int minutos = restante / 60;
        int segundos = restante % 60;

        int pendientes = Mathf.Max(0, total - salvados);

        string colorTiempo = restante <= 30
            ? "#FF5555"
            : "#FFFFFF";

        hud.text =
            "<color=#FF5555><b>EMERGENCIA ACTIVA</b></color>\n\n" +

            $"Tiempo restante: " +
            $"<color={colorTiempo}>{minutos:00}:{segundos:00}</color>\n\n" +

            $"Heridos o atrapados: {heridos}\n" +
            $"Desorientados: {desorientados}\n\n" +

            $"<color=#65E69A>Salvados: {salvados}/{total}</color>\n" +
            $"Pendientes: {pendientes}\n" +
            $"Objetivo minimo: {objetivo}\n" +
            $"Puntuacion: {puntuacionTotal} puntos";

        if (RescatesCompletos)
        {
            hud.text +=
                "\n\n<color=#65E69A>" +
                "<b>OBJETIVO COMPLETADO</b>\n" +
                "Presiona ENTER para finalizar la partida" +
                "</color>";
        }
    }

    public void Finalizar(bool exitoSolicitado)
    {
        if (Terminado)
            return;

        // No permitir finalizar exitosamente sin los rescates
        if (exitoSolicitado &&
            (!alarma || !RescatesCompletos))
        {
            return;
        }

        Terminado = true;

        bool exito =
            exitoSolicitado &&
            RescatesCompletos &&
            alarma;

        int misiones =
            (alarma ? 1 : 0) +
            (RescatesCompletos ? 1 : 0);

        int segundosTotales =
            Mathf.FloorToInt(tiempo);

        int minutos = segundosTotales / 60;
        int segundos = segundosTotales % 60;

        if (jugador)
            jugador.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (hud)
            hud.gameObject.SetActive(false);

        if (panel)
            panel.SetActive(true);

        if (texto)
        {
            string titulo = exito
                ? "EVACUACION EXITOSA"
                : "EVACUACION FALLIDA";

            string color = exito
                ? "#65E69A"
                : "#FF5555";

            texto.text =
                $"<size=42><color={color}><b>" +
                $"{titulo}</b></color></size>\n\n" +

                $"Tiempo de evacuacion: " +
                $"{minutos:00}:{segundos:00}\n\n" +

                $"Personas rescatadas: {salvados}/{total}\n" +

                $"Personas no rescatadas: " +
                $"{Mathf.Max(0, total - salvados)}\n\n" +

                $"PUNTUACION TOTAL: {puntuacionTotal} puntos\n\n" +

                $"Misiones cumplidas: {misiones}/2\n\n" +

                $"Alarma activada: " +
                $"{(alarma ? "SI" : "NO")}\n" +

                $"Objetivo de rescate: " +
                $"{(RescatesCompletos ? "COMPLETADO" : "INCOMPLETO")}\n\n" +

                "<color=#FFFF55>Presiona R para reiniciar</color>";
        }

        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
