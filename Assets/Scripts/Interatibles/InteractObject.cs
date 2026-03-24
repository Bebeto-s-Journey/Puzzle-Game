using UnityEngine;
using VisualeElemnts;


// This sctipt will get and manipualte mathod from VisualeInteration. 
//Evry visale ellements methods including mathods to show ui elements will be displayed in VisualeInteraction. 

// this script and the visualeInteraction script will be used for evry puzzle game.
    

[RequireComponent(typeof(VisualeInteraction))]
public class InteractObject : MonoBehaviour
{
    private VisualeInteraction interactor;
    [SerializeField] private ReusableUIElement confirmation;

    private void Awake()
    {
    }

    private void OnEnable()
    {
        interactor = GetComponent<VisualeInteraction>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (interactor == null | confirmation == null) 
        {
            Debug.LogWarning("on interactor in scene is null due to Place load system"); return;
        }
        if (collision.CompareTag("Player"))
        {
            interactor.InteractionFeedback();
            confirmation.CallConfirmationPanel(() => interactor.ShowPuzzle(), 0.5f);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (interactor == null | confirmation == null) 
        {
            Debug.LogWarning("on interactor in scene is null due to Place load system"); return;
        }
        if (collision.CompareTag("Player"))
        {
            interactor.StopInteractionFeedback();
        }
    }
}
