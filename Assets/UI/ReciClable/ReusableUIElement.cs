using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class ReusableUIElement : MonoBehaviour
{
    [Header("Confirmation Panel")]
    [SerializeField] private GameObject confirmationPanel;
    [SerializeField] private Button confirmation;
    [SerializeField] private Button decline;
    [Header("Undefine For Now")]

    [SerializeField] private GameObject unesignForNow;



    public delegate void CallMethod();

    private void Start()
    {
        confirmationPanel.SetActive(false);
    }
    private void OnEnable()
    {
        decline.onClick.AddListener(() => Close());
    }

    private void OnDisable()
    {
        decline.onClick.RemoveAllListeners();
    }


    // have to be called once 
    // Method To call to asing a methode to the confirmation button 
    public void CallConfirmationPanel(CallMethod method, float popUpTime)
    {
        StartCoroutine(ShowConfirmationPanel(() => Confirm(method), popUpTime));
    }

    private IEnumerator ShowConfirmationPanel(CallMethod method, float popUpTime)
    {
        ContextMaker._Context.ChangeContext(Context.Puzzle);
        yield return new WaitForSeconds(popUpTime);
        ActiveEndSetLestener(() => method());
    }
    private void ActiveEndSetLestener(Action callMethod)
    {
        confirmation.onClick.AddListener(() => callMethod());
        confirmationPanel.SetActive(true);
    }

    public void Confirm(CallMethod method)
    {
        method();
        confirmationPanel.SetActive(false);
        confirmation.onClick.RemoveAllListeners();
    }

    public void Close()
    {
        confirmationPanel.SetActive(false);
        ContextMaker._Context.ChangeContext(Context.Travel);
        confirmation.onClick.RemoveAllListeners();
    }
}
