using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    public void RestartLevel()
    {
        Time.timeScale = 1f;

        // Reinicia la escena
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        Debug.Log("🔄 Nivel reiniciado");
    }
}