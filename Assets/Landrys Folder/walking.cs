using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownPlayerController : MonoBehaviour
{
    void Start()
    {
    bluePickup.didBluePickup = false;
    redPickup.didRedPickup = false;
    purplePickup.didPurplePickup = false;
    }
    
    public float moveSpeed = 10.0f;
   
    [SerializeField] InputActionReference playerMove;

    // Update is called once per frame
    void Update()
    {
        if (GameController.Instance.State != GameState.FREE_ROAM)
            return;

        transform.Translate(
            playerMove.action.ReadValue<Vector2>() * moveSpeed * Time.deltaTime
        );
    }
}