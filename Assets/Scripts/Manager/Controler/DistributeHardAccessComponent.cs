using UnityEngine;
using NavMeshPlus.Components;
using Unity.Cinemachine;

public class DistributeHardAccessComponent : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private CinemachineBrain cameraBrain;

    public static NavMeshSurface _navMeshSource {  get; private set; }
    public static Transform _player { get; private set;}
    public static CinemachineBrain _cameraBrain { get; private set; }

    private void Awake()
    {
        _cameraBrain = cameraBrain;
        _player = FindAnyObjectByType<PuppetMovement>().transform;
    }

}
