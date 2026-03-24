using System;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

    public enum Context
    {
        Cinemat,
        Travel,
        Puzzle,
        Transition
    }
public class ContextMaker : MonoBehaviour
{
    public Context context { get; private set; }
    public Context lastContext;
    public event Action<Context> OnContextChange;
    public event Action OnPuzzleCompleted;

    public static ContextMaker _Context { get; private set; }

    private void Awake()
    {
        _Context = this;
    }

    private void Start()
    {
        ChangeContext(Context.Travel);
    }
    private void OnEnable()
    {
        OnPuzzleCompleted += _OnPuzzleCompleted;
    }

    public void TriggerOnPuzzleCompleted()
    {
        OnPuzzleCompleted?.Invoke();
    }

    private void OnDisable()
    {
        OnPuzzleCompleted -= _OnPuzzleCompleted;
        
    }
    private void _OnPuzzleCompleted()
    {
        ChangeContext(lastContext);
    }


    public void ChangeContext(Context nextContext)
    {
        lastContext = context;
        context = nextContext;
        OnContextChange?.Invoke(nextContext);
    }
    public Context GetContext()
    {
        return context;
    }
}
