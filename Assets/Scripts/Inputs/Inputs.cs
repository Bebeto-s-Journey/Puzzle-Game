using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inputs : MonoBehaviour
{
    public static Inputs _Inputs;

    [SerializeField] private ContextMaker contextMaker;
    public Vector3 touchPosition;
    public event Action OnClick;
    public Touch touch {  get; private set; }

    private void Awake()
    {
        _Inputs = this;
    }
    private void OnEnable()
    {
        OnClick += Cliked;
    }

    private void Cliked()
    {
        if (touch.phase == UnityEngine.TouchPhase.Began)
        {

            // To use later for event 
        }
    }

    private void Update()
    {
        //Todo : Use Event to avoid update  method on PuppetMovement
        if (Input.touchCount > 0)
        {
            if (contextMaker.GetContext() == Context.Travel)
                touchPosition = Camera.main.ScreenToWorldPoint(new Vector2(touch.position.x, touch.position.y));
            touch = Input.GetTouch(0);
           // OnClick?.Invoke();
        }
    }

    public Vector2 InputPos()
    {
        return (Vector2)touchPosition;
    }

    

}
