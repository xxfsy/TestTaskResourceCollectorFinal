public class BuildingModel : ISaveable
{
    private BuildingView _buildingView;

    public string ResourceName {  get; private set; }
    public int ProducedAmount { get; private set; }
    public int ProducingValue { get; private set; } // сколько ресурсов в тик

    public BuildingModel(BuildingView buildingView, string resourceName, int producingValue)
    {
        _buildingView = buildingView;
        ResourceName = resourceName;
        ProducingValue = producingValue;

        _buildingView.DisplayResourceName(ResourceName);
        _buildingView.DisplayProducedAmount(ProducedAmount);
    }

    public void SetNewProducedAmount(int newProducedAmount)
    {
        ProducedAmount = newProducedAmount;

        _buildingView.DisplayProducedAmount(ProducedAmount);
    }

    public void SetNewProducingSpeed(float tickCooldown)
    {
        _buildingView.DisplayProducingSpeed(ProducingValue, tickCooldown);
    }

    public void SaveData(GameData gameData)
    {
        gameData.ProducedResources[ResourceName] = ProducedAmount;
    }

    public void LoadData(GameData gameData)
    {
        if (gameData.ProducedResources.ContainsKey(ResourceName))
        {
            ProducedAmount = gameData.ProducedResources[ResourceName];

            _buildingView.DisplayResourceName(ResourceName);
            _buildingView.DisplayProducedAmount(ProducedAmount);
        }
    }
}
