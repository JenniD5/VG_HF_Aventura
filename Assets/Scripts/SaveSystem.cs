using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string GetPath(string username)
    {
        return Application.persistentDataPath + "/" + username + "_save.json";
    }

    public static void SavePlayer(PlayerData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(GetPath(data.username), json);
        Debug.Log("Guardado en: " + GetPath(data.username));
    }

    public static PlayerData LoadPlayer(string username)
    {
        string path = GetPath(username);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            Debug.Log("No se encontró archivo para: " + username);
            return null;
        }
    }
}

