using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.AI;


// for now i only bake when a poupet is crossing a gate
public class NavMeshControler : MonoBehaviour
{
    public NavMeshSurface placesGround;
    public NavMeshSurface houses;
    public static NavMeshControler Nav_Instance { get; private set; }
    private void Awake()
    {
        Nav_Instance = this;
        placesGround = FindAnyObjectByType<NavMeshSurface>();
        Gate.OnPupetCrossingGate += ReBake;  // BakeOnly when the player is crossing a gate. Gate crossing can not be canceled.
    }

    public void ReBake()
    {
      //  Bake();
    }

    public void Bake()
    {
        placesGround.BuildNavMesh();
    }
    public void SetWalkable(NavMeshModifier navMeshModifier)
    {
        navMeshModifier.area = 0;
    }
    public void SetUnwalkeble(NavMeshModifier navMeshModifier)
    {
        navMeshModifier.area = 1;
    }

    public void DeactivateOutSideNav()
    {
        placesGround.transform.gameObject.SetActive(false);
    }
    public void ActivateOutSideNav()
    {
        placesGround.transform.gameObject.SetActive(true);


    }
    public void DeactivateInSideNav()
    {
        houses.transform.gameObject.SetActive(false);
        ActivateOutSideNav();

    }
    public void ActivateInSideNav()
    {
        houses.transform.gameObject.SetActive(true);
        DeactivateOutSideNav();

    }



   

 
   
    
}
