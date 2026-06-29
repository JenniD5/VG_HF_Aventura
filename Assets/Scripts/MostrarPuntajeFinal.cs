using UnityEngine;
using TMPro;  // o UnityEngine.UI si usas Text normal

public class MostrarPuntajeFinal : MonoBehaviour
{
    public TMP_Text textoPuntaje;  // arrastra aquí tu objeto de texto en el inspector

    void Start()
    {
        int puntajeFinal = PlayerPrefs.GetInt("PuntajeFinal", 0);
        textoPuntaje.text = "Puntaje: " + puntajeFinal;
    }
}

