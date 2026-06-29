using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitMinigame : MonoBehaviour
{
    public void Exit()
    {
        string lastScene = PlayerPrefs.GetString("LastScene", "Mapa");
        SceneManager.LoadScene(lastScene);
    }
}
