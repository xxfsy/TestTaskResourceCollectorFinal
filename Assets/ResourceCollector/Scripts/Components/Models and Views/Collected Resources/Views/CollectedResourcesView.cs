using System.Collections.Generic;
using UnityEngine;

public class CollectedResourcesView : MonoBehaviour
{
    [SerializeField] private CollectedResourceView _collectedResourceViewPrefab;

    [SerializeField] private CollectedResourcePopUp _collectedResourcePopUpPrefab;

    [SerializeField] private Transform _collectedResourceViewsParent;

    private Dictionary<string, CollectedResourceView> _collectedResources = new Dictionary<string, CollectedResourceView>();

    private CollectedResourcePopUp _collectedResourcePopUp;

    public void Initialize()
    {
        _collectedResourcePopUp = Instantiate(_collectedResourcePopUpPrefab, transform.parent); // transform.parent чтобы в мэйнканвасе создал попап
        _collectedResourcePopUp.Initialize();
        _collectedResourcePopUp.HidePopUp();
    }

    public void UpdateCollectedResourcesView(KeyValuePair<string, int> collectedResource)
    {
        if (!_collectedResources.ContainsKey(collectedResource.Key))
        {
            _collectedResources[collectedResource.Key] = Instantiate(_collectedResourceViewPrefab, _collectedResourceViewsParent);
            _collectedResources[collectedResource.Key].Initialize(collectedResource.Key, collectedResource.Value);
        }
        else
        {
            _collectedResources[collectedResource.Key].UpdateCollectedResourceView(collectedResource.Value);
        }
    }

    public void DisplayPopUp(KeyValuePair<string, int> collectedResource)
    {
        _collectedResourcePopUp.UpdatePopUpInfo(collectedResource.Key, collectedResource.Value);
        _collectedResourcePopUp.DisplayPopUp();
    }
}
