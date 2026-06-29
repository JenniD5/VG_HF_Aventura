using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    public string sceneToLoad; // minijuego

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Guardar dónde estaba el jugador en el mapa
            PlayerPrefs.SetString("LastDoor", gameObject.name);
            PlayerPrefs.SetString("LastScene", SceneManager.GetActiveScene().name);

            Debug.Log("Guardando puerta: " + gameObject.name);

            // Ir al minijuego
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
