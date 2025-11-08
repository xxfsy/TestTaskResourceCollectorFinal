using TMPro;
using UnityEngine;

public class CollectedResourceView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resourceNameText, _collectedAmountText;

    public void Initialize(string resourceName, int collectedAmount)
    {
        _resourceNameText.SetText(resourceName);
        _collectedAmountText.SetText(collectedAmount.ToString());
    }

    public void UpdateCollectedResourceView(int newAmount)
    {
        _collectedAmountText.SetText(newAmount.ToString());
    }
}
