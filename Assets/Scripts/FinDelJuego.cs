using UnityEngine;
using TMPro; // 👈 importante para texto UI

public class FinDelJuego : MonoBehaviour
{
    public SendToGoogle sender; 

    [Header("UI")]
    public GameObject panelGanaste; 
    public TMP_Text textoFrambuesas; // 👈 referencia al texto

    private bool yaEnviado = false; // 👈 evita duplicados

    public void FinalizarPartida()
    {
        if (yaEnviado) return;
        yaEnviado = true;

        panelGanaste.SetActive(true);

        int frambuesas = GameManager.instance.ObtenerPuntos();

        // 🟣 Mostrar en pantalla
        textoFrambuesas.text = "Frambuesas cosechadas: " + frambuesas;

        // ⏱️ CAMBIO: Usamos 'unscaledTime' para evitar problemas con pausas o cargas de escena
        float tiempoActual = Time.unscaledTime;
        float tiempoTotalJugado = tiempoActual - ControlDeTiempo.tiempoDeInicio;

        // 🕵️‍♂️ LÍNEAS DE DIAGNÓSTICO: Revisa qué sale en tu consola de Unity con esto:
        Debug.Log("==🕵️‍♂️ REPORTE DE TIEMPO == ");
        Debug.Log("1. El juego lleva abierto en total: " + tiempoActual + " segundos.");
        Debug.Log("2. El jugador se registró en el segundo: " + ControlDeTiempo.tiempoDeInicio);
        Debug.Log("3. Resta final (Tiempo Total): " + tiempoTotalJugado + " segundos.");
        Debug.Log("======================== ");

        // 📤 Enviar a Google Sheets
        sender.EnviarDatos(
            GameManager.instance.nombreJugador,
            GameManager.instance.idEmpleado,
            frambuesas,
            tiempoTotalJugado
        );
    }
}