using System.Collections.Generic;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour, ITickable
{
    private List<ISaveable> _saveables;

    private PlayerPrefsSaveLoadService _saveLoadService;

    private GameData _gameData;

    public float TickCooldown { get; private set; }

    public void Initialize(List<ISaveable> saveables, PlayerPrefsSaveLoadService saveLoadService)
    {
        _saveables = saveables;
        _saveLoadService = saveLoadService;

        LoadGame();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
            SaveGame();
    }

#if UNITY_EDITOR
    private void OnApplicationQuit()
    {
        SaveGame();
    }
#endif

    public void SetTickCooldown(float cooldown)
    {
        TickCooldown = cooldown;
    }

    public void Tick()
    {
        SaveGame();
    }

    private void SaveGame()
    {
        foreach (ISaveable saveable in _saveables)
        {
            saveable.SaveData(_gameData);
        }

        _saveLoadService.SaveData(_gameData);
    }

    private void LoadGame()
    {
        _gameData = _saveLoadService.LoadData();

        foreach (ISaveable saveable in _saveables)
        {
            saveable.LoadData(_gameData);
        }
    }


}
