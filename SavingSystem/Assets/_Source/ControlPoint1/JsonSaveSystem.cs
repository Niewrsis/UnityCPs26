using UnityEngine;
using System.IO;

public class JsonSaveSystem : ISaveSystem
{
    private string filePath;

    public JsonSaveSystem(string fileName = "game_save.json")
    {
        filePath = Path.Combine(Application.persistentDataPath, fileName);
    }

    public void Save(GameSaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
        Debug.Log($"Game saved in: {filePath}");
    }

    public GameSaveData Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            return JsonUtility.FromJson<GameSaveData>(json);
        }
        return new GameSaveData();
    }

    public bool HasSave()
    {
        return File.Exists(filePath);
    }
}