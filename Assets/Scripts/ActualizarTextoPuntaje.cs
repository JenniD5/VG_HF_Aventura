using UnityEngine;
using TMPro;

public class ActualizarTextoPuntaje : MonoBehaviour
{
    public TextMeshProUGUI textoPuntaje;

    void Update()
    {
        textoPuntaje.text = $"Puntaje: {GameManager.instance.ObtenerPuntos()}";
    }
}
