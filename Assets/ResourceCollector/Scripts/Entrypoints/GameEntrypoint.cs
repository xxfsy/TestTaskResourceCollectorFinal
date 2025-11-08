using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class GameEntrypoint : MonoBehaviour
{
    [Header("Game settings")]
    [SerializeField] private FreeCameraMovement _mainCamera;
    [SerializeField] private NavMeshSurface _navMeshSurface;
    [SerializeField][Tooltip("Раз в сколько секунд будет срабатывать автосейв")] private float _intervalBetweenAutoSaves;

    [Header("Player settings")]
    [Header("General")]
    [SerializeField] private PlayerComposite _playerPrefab;
    [SerializeField] private Transform _playerSpawnPoint;
    [Header("Animator triggers names")]
    [SerializeField] private string _walkTriggerName;
    [SerializeField] private string _idleTriggerName;
    [SerializeField] private string _gatherTriggerName;

    [Header("Buildings settings")]
    [SerializeField] private List<BuildingConfig> _buildingsConfigs;
    [SerializeField] private List<Transform> _buildingsSpawnPoints;
    [SerializeField] private GameObject _parentForBuildings;

    [Header("Canvases")]
    [SerializeField] private Canvas _mainCanvas;

    [Header("Views")]
    [SerializeField] private CollectedResourcesView _collectedResourcesViewPrefab;
    [SerializeField] private GameObject _loadingScreen;

    [Header("Services")]
    [SerializeField] private TickService _tickServicePrefab;
    [SerializeField] private SaveLoadManager _saveLoadManagerPrefab;

    [Header("Debbuging")]
    [SerializeField] private bool _resetPlayerPrefs;

    private void Awake()
    {
        //Debugging
        Debug();

        InitializeGame();
    }

    private void InitializeGame()
    {
        //Loading screen on
        _loadingScreen.SetActive(true);

        //InputSystem Initialization
        InputSystem_Actions inputActions = new InputSystem_Actions();

        //Camera Initialization
        if (SystemInfo.deviceType == DeviceType.Desktop)
            _mainCamera.Initialize(false);
        else
            _mainCamera.Initialize(true);

        //UI Initialization
        //Collected Resources View Initialization
        CollectedResourcesView collectedResourcesView = Instantiate(_collectedResourcesViewPrefab, _mainCanvas.transform);
        collectedResourcesView.Initialize();

        //Buildings Initialization
        List<BuildingModel> buildingsModels = new List<BuildingModel>();
        List<BuildingPresenter> buildingsPresenters = new List<BuildingPresenter>();
        for (int i = 0; i < _buildingsConfigs.Count; i++)
        {
            BuildingView buildingView = Instantiate(_buildingsConfigs[i].BuildingPrefab, _buildingsSpawnPoints[i].position, Quaternion.identity, _parentForBuildings.transform);
            BuildingModel buildingModel = new BuildingModel(buildingView, _buildingsConfigs[i].ResourceName, _buildingsConfigs[i].ProducingValue);
            BuildingPresenter buildingPresenter = new BuildingPresenter(buildingModel);
            buildingPresenter.SetTickCooldown(_buildingsConfigs[i].BuildingTickCooldown);

            buildingsModels.Add(buildingModel);
            buildingsPresenters.Add(buildingPresenter);

            buildingView.Initialize(buildingPresenter);
        }

        //Player Initialization
        PlayerComposite player = Instantiate(_playerPrefab, _playerSpawnPoint.position, Quaternion.identity);
        NavMeshAgent playerAgent = player.GetComponent<NavMeshAgent>();
        Animator playerAnimator = player.GetComponent<Animator>();
        NavMeshMovement playerNavMeshMovement = new NavMeshMovement(playerAgent);
        playerNavMeshMovement.SetTickCooldown(0);
        CollectedResourcesModel playerCollectedResourcesModel = new CollectedResourcesModel(collectedResourcesView);
        player.Initialize(new DefaultAnimator(playerAnimator, _walkTriggerName, _idleTriggerName, _gatherTriggerName), new DefaultInput(inputActions, Camera.main), new DefaultInteraction(), playerNavMeshMovement, playerCollectedResourcesModel);

        //Services Initialization
        //Save Load Service Initialization
        SaveLoadManager saveLoadManager = Instantiate(_saveLoadManagerPrefab);

        List<ISaveable> saveables = new List<ISaveable>();
        saveables.Add(playerCollectedResourcesModel);
        foreach (BuildingModel model in buildingsModels)
        {
            saveables.Add(model);
        }

        saveLoadManager.SetTickCooldown(_intervalBetweenAutoSaves);
        saveLoadManager.Initialize(saveables, new PlayerPrefsSaveLoadService());
        //Tick Service Initialization
        TickService tickService = Instantiate(_tickServicePrefab);

        tickService.Register(saveLoadManager);
        tickService.Register(playerNavMeshMovement);
        foreach (BuildingPresenter presenter in buildingsPresenters)
        {
            tickService.Register(presenter);
        }

        //Baking NavMesh surface
        _navMeshSurface.BuildNavMesh();

        //Loading screen off
        _loadingScreen.SetActive(false);
    }

    private void Debug()
    {
        if(_resetPlayerPrefs)
            PlayerPrefs.DeleteAll();
    }
}
