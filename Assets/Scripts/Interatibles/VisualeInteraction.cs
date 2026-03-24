using System.Collections;
using UnityEngine;

namespace VisualeElemnts
{
   
    public class VisualeInteraction : MonoBehaviour
    {
        [SerializeField] private GameObject visualeElement;
        [SerializeField] private GameObject puzzle;

        public float showPuzzleWaitTime = 0.5f;
        private void Start()
        {
            visualeElement.SetActive(false);
            puzzle.SetActive(false);
        }
        private void OnMouseDown()
        {
            //visualeElement.SetActive(true);
        }
        private void OnMouseExit()
        {
          //  visualeElement.SetActive(false);
        }

        public void DectivateSelectHalo()
        {
            visualeElement.SetActive(false);
        }
        public void InteractionFeedback()
        {
            visualeElement.SetActive(true);
        }
        public void StopInteractionFeedback()
        {
            visualeElement.SetActive(false);
        }

        public void ShowPuzzle()
        {
            
            puzzle.SetActive(true);
        }
    }

}
