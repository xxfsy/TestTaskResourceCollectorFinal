using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectedResourcePopUp : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _announcementText, _resourceNameText, _collectedAmountText, _closeButtonText;

    [SerializeField] private Button _closeButton;

    [SerializeField] private string _announcement, _textForCloseButton;

    public void Initialize()
    {
        _announcementText.SetText(_announcement);
        _closeButtonText.SetText(_textForCloseButton);
    }

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(HidePopUp);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(HidePopUp);
    }

    public void UpdatePopUpInfo(string resourceName, int collectedAmount)
    {
        _resourceNameText.SetText(resourceName);
        _collectedAmountText.SetText(collectedAmount.ToString());
    }

    public void DisplayPopUp()
    {
        gameObject.SetActive(true);
    }

    public void HidePopUp()
    {
        gameObject.SetActive(false);
    }
}
