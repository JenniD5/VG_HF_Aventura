using UnityEngine;

public class PlayerProgress : MonoBehaviour
{
    public int playerLevel = 1;
    public int currentXP = 0;
    public int xpToNextLevel = 100;

    public void AddXP(int amount)
    {
        currentXP += amount;

        if (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    void LevelUp()
    {
        playerLevel++;
        currentXP = 0;
        xpToNextLevel += 50;

        Debug.Log("Subiste a nivel " + playerLevel);
    }
}