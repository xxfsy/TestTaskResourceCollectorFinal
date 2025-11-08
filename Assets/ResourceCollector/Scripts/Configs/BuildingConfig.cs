using UnityEngine;

[CreateAssetMenu(fileName = "BuildingConfig", menuName = "Configs/BuildingConfig")]
public class BuildingConfig : ScriptableObject
{
    [field: SerializeField] public BuildingView BuildingPrefab { get; private set; }
    [field: SerializeField] public string ResourceName { get; private set; }
    [field: SerializeField] public int ProducingValue { get; private set; }
    [field: SerializeField][Tooltip("Раз в сколько секунд будет срабатывать тик")] public float BuildingTickCooldown { get; private set; }
}
