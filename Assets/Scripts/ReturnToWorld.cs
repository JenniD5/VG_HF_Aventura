using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToWorld : MonoBehaviour
{
    public void ReturnToMainWorld()
    {
        SceneManager.LoadScene("level2");
    }
}

