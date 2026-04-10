public interface ISaveSystem
{
    void Save(GameSaveData data);
    GameSaveData Load();
    bool HasSave();
}