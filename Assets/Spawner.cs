using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public TimedItem prefab; // prefab genérico para los ítems
    public Transform spawnArea;
    public float spawnInterval = 1.5f;

    private ItemType[] currentRoundItems;
    private bool spawning = false;

    public void SetRoundItems(ItemType[] items)
    {
        currentRoundItems = items;
    }

    public void StartSpawning()
    {
        if(currentRoundItems.Length == 0) return;
        spawning = true;
        StartCoroutine(SpawnLoop());
    }

    public void StopSpawning()
    {
        spawning = false;
        StopAllCoroutines();
    }

    IEnumerator SpawnLoop()
    {
        while(spawning)
        {
            SpawnItem();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnItem()
    {
        int idx = Random.Range(0, currentRoundItems.Length);
        TimedItem newItem = Instantiate(prefab, GetRandomPosition(), Quaternion.identity);
        newItem.type = currentRoundItems[idx];
        newItem.lifeTime = 2f; // puedes ajustar por dificultad
    }

    Vector3 GetRandomPosition()
    {
        float x = Random.Range(-spawnArea.localScale.x/2, spawnArea.localScale.x/2);
        float y = Random.Range(-spawnArea.localScale.y/2, spawnArea.localScale.y/2);
        return spawnArea.position + new Vector3(x, y, 0);
    }

    public TimedItem FindClosestItem(ItemType type)
    {
        TimedItem[] items = FindObjectsOfType<TimedItem>();
        float minDist = float.MaxValue;
        TimedItem closest = null;
        foreach(var i in items)
        {
            if(i.type == type)
            {
                float dist = Vector3.Distance(i.transform.position, Vector3.zero);
                if(dist < minDist) { minDist = dist; closest = i; }
            }
        }
        return closest;
    }
}

