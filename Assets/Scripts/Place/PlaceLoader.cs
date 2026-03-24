
using System;
using System.Collections;
using UnityEngine;


// This class should be a chile of a poupet (Player)
public class PlaceLoader : MonoBehaviour
{
    [SerializeField] private Places places;
    public static event Action<Places> OnPUpetEnterNewErea; // called by Places / NavemeshControler
    public enum TriggerType
    {
        CloseTrigger,
        FareTrigger
    }

    private void Awake()
    {
        places = transform.parent.GetComponent<Places>();   
    }

    public TriggerType triggerType;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("ColliderToTriggerPlaces") & triggerType == TriggerType.FareTrigger)
        {
            places.LoadVisualElements();
        }
        if (collision.CompareTag("ColliderToTriggerPlaces") & triggerType == TriggerType.CloseTrigger)
        {
            places.LoadLogics();
        }
        if (collision.CompareTag("Player") & triggerType == TriggerType.FareTrigger)
        {
            StartCoroutine(CameraSwitchDelay());
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("ColliderToTriggerPlaces") & triggerType == TriggerType.FareTrigger)
        {
            places.UnloadVisualElements();

        }
        if (collision.CompareTag("ColliderToTriggerPlaces") & triggerType == TriggerType.CloseTrigger)
        {
            places.UnloadLogics();

        }
    }

    private IEnumerator CameraSwitchDelay()
    {
        yield return new WaitForSeconds(0.3f);
        OnPUpetEnterNewErea?.Invoke(places);
    }
}
