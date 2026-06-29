using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelNode : MonoBehaviour
{
    public string sceneToLoad;        
    public bool unlocked = false;     
    public string unlockKey;          
    public string completedKey;       

    private void Start()
    {
        if(!string.IsNullOrEmpty(unlockKey))
        {
            unlocked = PlayerPrefs.GetInt(unlockKey, 0) == 1;
        }

        if(!string.IsNullOrEmpty(completedKey))
        {
            if(PlayerPrefs.GetInt(completedKey, 0) == 1)
            {
                unlocked = false;
            }
        }

        Debug.Log(gameObject.name + " | Unlocked: " + unlocked + " | Scene: " + sceneToLoad);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger detectado por: " + other.name);

        if(unlocked && other.CompareTag("Player"))
        {
            // 🟢 Guardar puerta (nombre del nodo)
            PlayerPrefs.SetString("LastDoor", gameObject.name);

            // 🟢 Guardar posición como respaldo
            PlayerPrefs.SetFloat("LastX", other.transform.position.x);
            PlayerPrefs.SetFloat("LastY", other.transform.position.y);
            PlayerPrefs.SetFloat("LastZ", other.transform.position.z);

            PlayerPrefs.Save();

            Debug.Log("Cargando escena: " + sceneToLoad);
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}