using Newtonsoft.Json;
using UnityEngine;

public class PlayerPrefsSaveLoadService
{
    private const string _saveKey = "gameData";

    private JsonSerializerSettings _settings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.All
    };

    public void SaveData(GameData gameData)
    {
        string json = JsonConvert.SerializeObject(gameData, _settings);
        Debug.Log("save: " + json); 

        PlayerPrefs.SetString(_saveKey, json);

        PlayerPrefs.Save();
    }

    public GameData LoadData()
    {
        if (!PlayerPrefs.HasKey(_saveKey))
        {
            return new GameData();
        }

        string json = PlayerPrefs.GetString(_saveKey);
        Debug.Log("load: " + json); 

        return JsonConvert.DeserializeObject<GameData>(json, _settings);
    }
}
