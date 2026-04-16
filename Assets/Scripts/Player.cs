using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    Vector2 movement;
    Rigidbody rbPlayer;
    [SerializeField] private float clampX = 2f;
    [SerializeField] private float clampZ = 2f  ;

    private void Awake()
    {
        rbPlayer = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        ProcessMove();
    }

    public void ProcessMove()
    {
        Vector3 currentPosition = rbPlayer.position;
        Vector3 movementPosition = new Vector3 (movement.x, 0, movement.y) * moveSpeed * Time.fixedDeltaTime;
        Vector3 newPosition = currentPosition + movementPosition;
        newPosition.x = Mathf.Clamp(newPosition.x, -clampX, clampX);
        newPosition.z = Mathf.Clamp(newPosition.z, -clampZ, clampZ);
        rbPlayer.position = newPosition;
    }

    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        Debug.Log(movement);
    }
}
