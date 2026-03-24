using UnityEngine;

public class Slide : MonoBehaviour
{
    [SerializeField] private Transform toSlide; 
    [SerializeField] private Transform destination;
    [SerializeField] private ContextMaker context;


    public Vector2 initPos;
    Vector2 initScale;
    bool canSlide = true;

    private void OnEnable()
    {
        initPos = toSlide.position;
        initScale = destination.localScale;
    }
    private void OnDisable()
    {
        ResetPuzzle();
    }
    private void Update()
    {
        if(canSlide)
        Move();

        ScaleDestination();
    }

    private void Move()
    {
      
        if (Inputs._Inputs.touch.phase == TouchPhase.Moved)
        {
            float distance = Vector2.Distance(toSlide.position, Inputs._Inputs.touch.position);


            if (distance <= 110)
            {
                Vector3 touchPos = new Vector3(Inputs._Inputs.touch.position.x, 0, 0);
                if (touchPos.x >= initPos.x )
                {
                    toSlide.position += touchPos * Time.deltaTime * 3;
                }
            }
        }
        if (Inputs._Inputs.touch.phase == TouchPhase.Ended)
        {
            toSlide.position = initPos;
        }
       
    }


        // When refactoring move this to a differe,ce sctipt. A script for the visuale effet. 
    private void ScaleDestination()
    {
        float distance = Vector2.Distance(toSlide.position, destination.position);

        if (distance <= 110)
        {
            destination.localScale = new Vector2(initScale.x + 0.2f, initScale.y + 0.2f);
            canSlide = false;
            toSlide.position = destination.position;
            PuzlleCopleted();
        }
        else
        {
            destination.localScale = initScale;
        }
    }

    private void PuzlleCopleted()
    {
        gameObject.SetActive(false);
        context.TriggerOnPuzzleCompleted();
    }

    private void ResetPuzzle()
    {
        toSlide.position = initPos;
        destination.localScale = initScale;
        canSlide = true;
    }
}
