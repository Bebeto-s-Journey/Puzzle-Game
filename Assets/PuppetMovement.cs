using System;
using UnityEngine;
using UnityEngine.AI;

public class PuppetMovement : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agentNavMesh;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform playerSpriteTraasform;
    [SerializeField] private Animator an;
    public static Action<Vector2> MovePlayerOnCall;


    private void Awake()
    {
        agentNavMesh = GetComponent<NavMeshAgent>();
        agentNavMesh.updateRotation = false;
        agentNavMesh.updateUpAxis = false;
        MovePlayerOnCall += MoveOnCall;
    }

    private void Door_OnplayerCrooseDoor(Vector2 obj)
    {
        agentNavMesh.SetDestination(obj);
    }

    private void MoveOnCall(Vector2 position)
    {
        agentNavMesh.SetDestination(position);
    }

    private void Start()
    {
        Inputs._Inputs.touchPosition = transform.position;
       // Inputs._Inputs.OnClick += Move;
    }
    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (ContextMaker._Context.GetContext() == Context.Travel || ContextMaker._Context.GetContext() == Context.Transition)
        {
            movePlayer();
            Flipe();
            an.SetBool("IsMoving", PlayerIsMoving);
        }
    }

    private void movePlayer()
    {
        Vector2 touchPos = Inputs._Inputs.InputPos();
        agentNavMesh.SetDestination(touchPos);
    }

    private bool PlayerIsMoving => !(!agentNavMesh.pathPending &&
        agentNavMesh.remainingDistance <= agentNavMesh.stoppingDistance &&
        (!agentNavMesh.hasPath || agentNavMesh.velocity.sqrMagnitude == 0f));

    private void Flipe()
    {
        if (Inputs._Inputs.InputPos().x > transform.position.x)
        {
            playerSpriteTraasform.localScale = new Vector3(1, 1, 1);    
        }
        if (Inputs._Inputs.InputPos().x < transform.position.x)
        {
            playerSpriteTraasform.localScale = new Vector3(-1, 1, 1);    
        }
    }

    public void NaveMesh()
    {
        
    }

   /* private Vector2 Velocity()
    {
        return (transform.position - lastPos) / Time.deltaTime;
    }*/
}



