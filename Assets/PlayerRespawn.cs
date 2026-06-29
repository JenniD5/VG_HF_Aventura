using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 respawnPoint;

    private void Start()
    {
        respawnPoint = transform.position; // punto inicial
    }

    public void UpdateCheckpoint(Vector3 newPosition)
    {
        respawnPoint = newPosition;
        Debug.Log("Checkpoint actualizado a: " + respawnPoint);
    }

    public void Respawn()
    {
        transform.position = respawnPoint;
        Debug.Log("Jugador reapareció en: " + respawnPoint);
    }
}
