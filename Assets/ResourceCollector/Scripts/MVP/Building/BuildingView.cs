using TMPro;
using UnityEngine;

public class BuildingView : MonoBehaviour
{
    private BuildingPresenter _buildingPresenter;
    
    [SerializeField] private TextMeshProUGUI _resourceNameText, _producedAmountText, _producingSpeedText;

    [SerializeField] private string _prefixForSpeed = "sec";

    [field: SerializeField] public Transform PositionForGatheringPlayer { get; private set; }

    public void Initialize(BuildingPresenter buildingPresenter)
    {
        _buildingPresenter = buildingPresenter;
    }

    public void DisplayResourceName(string name)
    {
        _resourceNameText.SetText(name);
    }

    public void DisplayProducedAmount(int amount)
    {
        _producedAmountText.SetText(amount.ToString());
    }

    public void DisplayProducingSpeed(int value, float tickCooldown)
    {
        _producingSpeedText.SetText(value.ToString() + " / " + tickCooldown.ToString() + _prefixForSpeed); 
    }

    public bool HandleTryingToGatherResources(out (string, int) gatheredResources)
    {
        return _buildingPresenter.TryToGatherResources(out gatheredResources);
    }
}
