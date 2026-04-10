using UnityEngine;

public class PlayerPrefsSaveSystem : ISaveSystem
{
    private const string ScoreKey = "TotalScore";
    private const string TimeKey = "TotalPlayTime";

    public void Save(GameSaveData data)
    {
        PlayerPrefs.SetInt(ScoreKey, data.totalScore);
        PlayerPrefs.SetFloat(TimeKey, data.totalPlayTime);
        PlayerPrefs.Save();
        Debug.Log("Game save in PlayerPrefs");
    }

    public GameSaveData Load()
    {
        GameSaveData data = new GameSaveData();
        data.totalScore = PlayerPrefs.GetInt(ScoreKey, 0);
        data.totalPlayTime = PlayerPrefs.GetFloat(TimeKey, 0f);
        return data;
    }

    public bool HasSave()
    {
        return PlayerPrefs.HasKey(ScoreKey) || PlayerPrefs.HasKey(TimeKey);
    }
}