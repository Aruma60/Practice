using UnityEngine;

public class RestorePlayerPosition : MonoBehaviour
{
    private void Start()
    {
        if (PlayerPosition.Instance != null)
        {
            transform.position = PlayerPosition.Instance.SavedPosition;
        }
    }
}