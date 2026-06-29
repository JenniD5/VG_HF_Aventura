using UnityEngine;

public class TimedItem : MonoBehaviour
{
    public ItemType type;          // Tipo de ítem (Berry, EPP, Document, Trash, etc.)
    public float lifeTime = 2f;    // Segundos antes de desaparecer
    private float timer = 0f;

    void Update()
    {
        // Contador de tiempo
        timer += Time.deltaTime;

        // Si se acaba el tiempo del ítem
        if (timer >= lifeTime)
        {
            // Notificar al GameManagerSpawner que el ítem se escapó
            if (GameManagerSpawner.Instance != null)
            {
                GameManagerSpawner.Instance.ItemMissed(type);
            }
            else
            {
                Debug.LogWarning("No hay GameManagerSpawner en escena.");
            }

            // Destruir el objeto para limpiar la escena
            Destroy(gameObject);
        }
    }
}

