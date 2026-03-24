using System;
using UnityEngine;

public class Gate : MonoBehaviour
{

    // i need i class scalled Interupter that can have methods like for prventing the game to get eny inputs 
    //(ex : in Transition Conteext), or posing the game while in Puzzle mode...
    // The gat class should only car aboute moving the pupets to a nother parte of the map not chaging context or baking 

    public static Action OnPupetCrossingGate;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ContextMaker._Context.ChangeContext(Context.Transition);
            if (DAUtile.Transform2IsRignt(transform, collision.transform))
            {
                Inputs._Inputs.touchPosition = new Vector2(transform.position.x - 16, transform.position.y);
            }
            else
            {
                Inputs._Inputs.touchPosition = new Vector2(transform.position.x + 16, transform.position.y);
            }

            OnPupetCrossingGate?.Invoke();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            ContextMaker._Context.ChangeContext(Context.Travel);

        }
    }

   
}
