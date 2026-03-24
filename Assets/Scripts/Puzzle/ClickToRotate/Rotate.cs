using UnityEngine;

public class Rotate : MonoBehaviour
{
    private void OnMouseDown()
    {
        transform.Rotate(0, 0, 90);
    }
}
