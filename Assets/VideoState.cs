using UnityEngine;

public class VideoState : MonoBehaviour
{
    public static VideoState Instance;
    public bool videoYaMostrado = false;

    void Awake()
    {
        // Evita duplicados
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        // ❌ No usamos DontDestroyOnLoad porque todo ocurre en la misma escena
    }
}
