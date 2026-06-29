[System.Serializable]
public class PlayerData
{
    public string username;
    public int level;
    public int experience;

    public PlayerData(string username, int level, int experience)
    {
        this.username = username;
        this.level = level;
        this.experience = experience;
    }
}

