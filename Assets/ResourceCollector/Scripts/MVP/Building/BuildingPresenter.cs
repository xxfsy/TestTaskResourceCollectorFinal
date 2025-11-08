public class BuildingPresenter : ITickable
{
    private BuildingModel _buildingModel;

    public float TickCooldown { get; private set; }

    public BuildingPresenter(BuildingModel buildingModel)
    {
        _buildingModel = buildingModel;
    }

    public void SetTickCooldown(float cooldown)
    {
        TickCooldown = cooldown;

        _buildingModel.SetNewProducingSpeed(TickCooldown);
    }

    public void Tick()
    {
        ProduceResources();
    }

    public bool TryToGatherResources(out (string, int) gatheredResources)
    {
        if (_buildingModel.ProducedAmount > 0)
        {
            gatheredResources = (_buildingModel.ResourceName, _buildingModel.ProducedAmount);
            _buildingModel.SetNewProducedAmount(0);
            return true;
        }
        else
        {
            gatheredResources = (null, 0);
            return false;
        }
    }

    private void ProduceResources()
    {
        int newAmountOfResources = _buildingModel.ProducedAmount + _buildingModel.ProducingValue;
        _buildingModel.SetNewProducedAmount(newAmountOfResources);
    }
}
