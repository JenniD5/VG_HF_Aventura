using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEnd : MonoBehaviour
{
    public string mapSceneName = "WorldMap"; // Escena del mapa
    public string nextLevelKey;              // Clave del siguiente mundo a desbloquear
    public string completedKey;              // Clave del nivel actual para marcar como completado

    public void CompleteLevel()
    {
        // 1️⃣ Desbloquea el siguiente mundo
        if(!string.IsNullOrEmpty(nextLevelKey))
        {
            PlayerPrefs.SetInt(nextLevelKey, 1);
        }

        // 2️⃣ Marca este nivel como completado
        if(!string.IsNullOrEmpty(completedKey))
        {
            PlayerPrefs.SetInt(completedKey, 1);
        }

        // 3️⃣ Guarda todos los cambios
        PlayerPrefs.Save();

        // 4️⃣ Regresa al mapa
        SceneManager.LoadScene(mapSceneName);
    }
}