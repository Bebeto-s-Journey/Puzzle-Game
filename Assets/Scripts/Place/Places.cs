using UnityEngine;
using NavMeshPlus.Components;
using System;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using System.Threading.Tasks;

// Evrytime The collider hit the player bake, witch is bad cuz even if the player is not going to another place the script bake.
// Now the Bake only When the player is traslating to a nther places (Bake is trigger by Gate class)// I cahge it The gate class do only move pupets 
public class Places : MonoBehaviour // This class do three thing : Holding methods, gather data and manage them. Witch is bad 
{
    [SerializeField] private GameObject visualElements;
    [SerializeField] private GameObject logics;
    private NavMeshSurface NaveMeshSource;
    [SerializeField] private NavMeshModifier navModifier;

    [Tooltip("Technicale element of a place. Like camera or puzzle")]
    [SerializeField] private PlacesElements placesElements;
    private void Awake()
    {
        placesElements.cameraSetup.Initialize();
    }

    private void Start()
    {
        NaveMeshSource = DistributeHardAccessComponent._navMeshSource;
        UnloadVisualElements();
        UnloadLogics();
        placesElements.cameraSetup.camera.Follow = DistributeHardAccessComponent._player;
        placesElements.cameraSetup.follow.TrackerSettings.BindingMode = BindingMode.WorldSpace;
    }
    private void OnEnable()
    {
        PlaceLoader.OnPUpetEnterNewErea += ActivateCamera;
    }

    private void OnDisable()
    {
        PlaceLoader.OnPUpetEnterNewErea -= ActivateCamera;
    }

    #region Places Elements
    private void ActivateCamera(Places place)
    {
        if (place == this)
        {
            placesElements.cameraSetup.camera.Prioritize();
        }
    }

    #endregion

    #region LoadMethod
    public void LoadVisualElements()
    {
        visualElements.SetActive(true);
    }
    public void LoadLogics()
    {
        logics.SetActive(true);

    }
    public void UnloadVisualElements()
    {
        visualElements.SetActive(false);
    }
    public void UnloadLogics()
    {
        logics.SetActive(false);
    }
    #endregion
}
[Serializable]
public class PlacesElements
{
    public CameraSetup cameraSetup;


}

[Serializable] 
public class CameraSetup
{
    public void Initialize()
    {
        follow = camera.transform.GetComponent<CinemachineFollow>();
        confiner = camera.transform.GetComponent<CinemachineConfiner2D>();
    }
    public CinemachineCamera camera;

    public CinemachineConfiner2D confiner { get; private set; }
    public CinemachineFollow follow { get; private set; }
}