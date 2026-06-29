using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            Debug.LogWarning("No se encontró el Player");
            return;
        }

        if (PlayerPrefs.HasKey("LastDoor"))
        {
            string lastDoor = PlayerPrefs.GetString("LastDoor");
            Debug.Log("Última puerta: " + lastDoor);

            GameObject door = GameObject.Find(lastDoor);

            if (door != null)
            {
                Transform spawnPoint = door.transform.Find("SpawnPoint");

                if (spawnPoint != null)
                {
                    player.transform.position = spawnPoint.position;
                }
                else
                {
                    player.transform.position = door.transform.position;
                }

                return;
            }
            else
            {
                Debug.LogWarning("No se encontró la puerta: " + lastDoor);
            }
        }

        Debug.Log("Spawn por defecto");
    }
}