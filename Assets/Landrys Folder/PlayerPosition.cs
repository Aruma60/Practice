using UnityEngine;

public class PlayerPosition : MonoBehaviour
{
    public static PlayerPosition Instance;

    public Vector3 SavedPosition;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SavePosition(Vector3 position)
    {
        SavedPosition = position;
    }
}