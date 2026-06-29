using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTeleport : MonoBehaviour
{
    [Header("Configuración de puerta")]
    public string miniGameSceneName = "memorama";
    public string doorID = "Puerta1"; // identificador único

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Guardamos puerta y posición
            PlayerPrefs.SetString("LastDoor", doorID);
            PlayerPrefs.SetFloat("LastX", other.transform.position.x);
            PlayerPrefs.SetFloat("LastY", other.transform.position.y);
            PlayerPrefs.SetFloat("LastZ", other.transform.position.z);

            PlayerPrefs.Save();

            // Cargamos la escena del minijuego
            SceneManager.LoadScene(miniGameSceneName);
        }
    }
}
