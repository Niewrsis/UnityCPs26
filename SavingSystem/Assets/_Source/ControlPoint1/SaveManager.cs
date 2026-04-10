using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Save System Configuration")]
    [SerializeField] private SaveSystemType saveSystemType = SaveSystemType.Json;

    private ISaveSystem saveSystem;
    private Clicker clicker;
    private GameTimer gameTimer;

    private enum SaveSystemType
    {
        Json,
        PlayerPrefs
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        switch (saveSystemType)
        {
            case SaveSystemType.Json:
                saveSystem = new JsonSaveSystem();
                break;
            case SaveSystemType.PlayerPrefs:
                saveSystem = new PlayerPrefsSaveSystem();
                break;
        }
    }

    private void Start()
    {
        clicker = FindAnyObjectByType<Clicker>();
        gameTimer = FindAnyObjectByType<GameTimer>();
        LoadGame();
    }

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();
        data.totalScore = clicker.GetTotalScore();
        data.totalPlayTime = gameTimer.GetElapsedTime();
        saveSystem.Save(data);
    }

    public void LoadGame()
    {
        if (!saveSystem.HasSave())
        {
            Debug.Log("Save doesn't found. Starting new game.");
            return;
        }
        GameSaveData data = saveSystem.Load();
        clicker.SetTotalScore(data.totalScore);
        Debug.Log($"Game Loaded. Score: {data.totalScore}, Time: {data.totalPlayTime}");
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
}