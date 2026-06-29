using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null)
            {
                respawn.UpdateCheckpoint(transform.position); // actualiza el respawn point
            }

            // Opcional: avisar al GameManager
            GameManager.instance.ActivarCheckpoint(0, transform.position);
        }
        
    }


}
