using System.Collections.Generic;

public class CollectedResourcesModel : ISaveable
{
    private Dictionary<string, int> _collectedResources = new Dictionary<string, int>();

    private CollectedResourcesView _collectedResourcesView;

    public CollectedResourcesModel(CollectedResourcesView collectedResourcesView) 
    {
        _collectedResourcesView = collectedResourcesView;
    }

    public void AddResource(string name, int amount)
    {
        if (!_collectedResources.ContainsKey(name))
            _collectedResources[name] = 0;

        _collectedResources[name] += amount;

        _collectedResourcesView.DisplayPopUp(new KeyValuePair<string, int>(name, amount)); 
        _collectedResourcesView.UpdateCollectedResourcesView(new KeyValuePair<string, int>(name, _collectedResources[name]));
    }

    public void SaveData(GameData gameData)
    {
        foreach (KeyValuePair<string, int> collecterResource in _collectedResources)
        {
            gameData.CollectedResources[collecterResource.Key] = collecterResource.Value;
        }
    }

    public void LoadData(GameData gameData)
    {
        foreach (KeyValuePair<string, int> collecterResource in gameData.CollectedResources)
        {
            _collectedResources[collecterResource.Key] = collecterResource.Value;

            _collectedResourcesView.UpdateCollectedResourcesView(collecterResource);
        }
    }
}
