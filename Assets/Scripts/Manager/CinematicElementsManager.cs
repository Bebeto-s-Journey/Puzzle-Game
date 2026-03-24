using UnityEngine;
using System.Collections.Generic;


[RequireComponent (typeof(ContextMaker))]
public class CinematicElementsManager : MonoBehaviour
{
    private ContextMaker contextMaker;

    private void OnEnable()
    {
        contextMaker.OnContextChange += ContextChaged;
    }


    private void OnDisable()
    {
        
        contextMaker.OnContextChange -= ContextChaged;
    }
    private void ContextChaged( Context context)
    {
        if (context != Context.Cinemat) return;
    }

    // Get All the cinematics that are needed put them in a queue and play them when needed. 
    // Why a queue because in a queue i dont have to set a int for index
}


public class CinematicQueue
{
    private Queue<CinematicElements> queue = new();

    public void Enqueue(CinematicElements elements) => queue.Enqueue(elements);
    public void PlayNext() => queue.Dequeue()?.Play();
}
