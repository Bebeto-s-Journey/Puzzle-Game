using UnityEngine;

public static class DAUtile 
{
    public static void ActivateGameObject(GameObject gameObject)
    {
        gameObject.SetActive(true);
    }
    public static void DeactivateGameObject(GameObject gameObject)
    {
        gameObject.SetActive(false);
    }

    public static  bool Transform2IsRignt(Transform transform1, Transform transform)
    {
        if (transform1.position.x < transform.position.x) return true;
        else return false;
    }
}
