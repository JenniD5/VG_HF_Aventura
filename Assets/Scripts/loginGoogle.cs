using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginGoogle : MonoBehaviour
{
    public TMP_InputField nombre;
    public TMP_InputField id;

    public SendToGoogle sender; // 👈 referencia al script

    public void Iniciar()
    {
        // ✅ Guardar en GameManager
        GameManager.instance.nombreJugador = nombre.text;
        GameManager.instance.idEmpleado = id.text;

        // ⏱️ ¡AQUÍ INICIAMOS EL CRONÓMETRO!
        // Guardamos el tiempo exacto en el que el jugador inicia la aventura
        ControlDeTiempo.tiempoDeInicio = Time.time;

        // ✅ (Opcional) enviar desde aquí
        // Nota: Si dejas esto activo, se creará una fila en tu Google Sheet con 0 frambuesas y 0 tiempo 
        // cuando el jugador inicie, y luego OTRA fila cuando termine. 
        // Si solo quieres el resultado final, puedes comentar o borrar este bloque 'sender.EnviarDatos'.
        sender.EnviarDatos(
            GameManager.instance.nombreJugador,
            GameManager.instance.idEmpleado,
            0,          // monedas (si aún no tienes)
            0f          // tiempo (si aún no tienes)
        );

        SceneManager.LoadScene("IntroScene");
    }
}
