using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class House : MonoBehaviour
{
    [SerializeField] private GameObject visuale;
    [SerializeField] private GameObject interior;

    [Header("DOO LOGIC")]
    [SerializeField] Transform enterDoorPosition;
    [SerializeField] Transform exitDoorPosition;
    [SerializeField] Transform outTranslatePosition;
    [SerializeField] Transform inTranslatePosition;
    bool wantToEnter;
    bool wantToExit;
    bool inHouse = false;
    bool enter = false;

    private void Awake()
    {
        DontDestroyOnLoad(this);
    }
    private void OnEnter()
    {
        DAUtile.DeactivateGameObject(visuale);
        DAUtile.ActivateGameObject(interior);
        //dontDestroyOnLoad.MoveObjectsInHouseScene(gameObject);
        SceneManager.LoadSceneAsync(1);
        DistributeHardAccessComponent._player.position = inTranslatePosition.position;
    }
    private void Exit()
    {
        DAUtile.DeactivateGameObject(interior);
        DAUtile.ActivateGameObject(visuale);
        SceneManager.LoadSceneAsync(0);
        DistributeHardAccessComponent._player.position = outTranslatePosition.position;
        Destroy(gameObject);
        //dontDestroyOnLoad.MoveObjectsInHouseScene(gameObject);
        //dontDestroyOnLoad.DelateFromObbjectToTransfaire(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && wantToEnter && !inHouse)
        {
            enter = true;
            Inputs._Inputs.touchPosition = inTranslatePosition.position;
            OnEnter();
            inHouse = true;
        }
        if (collision.CompareTag("Player") && wantToExit && inHouse)
        {
            if (!enter)
                Inputs._Inputs.touchPosition = outTranslatePosition.position;

            Exit();
            inHouse = false;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
        }
        if (collision.CompareTag("Player") && wantToExit)
        {
            enter = false;
        }
    }


    #region DOO_LOGIC

    private void Update()
    {
        float distance = Vector2.Distance(Inputs._Inputs.touchPosition, enterDoorPosition.position);
        if (distance < 5)
        {
            wantToEnter = true;
        }else
        {
            wantToEnter = false;
        }
        float distances = Vector2.Distance(Inputs._Inputs.touchPosition, exitDoorPosition.position);
        if (distances < 3 && enter)
        {
            wantToExit = true;
        }else
        {
            wantToExit = false;
        }
    }
    #endregion 
}
