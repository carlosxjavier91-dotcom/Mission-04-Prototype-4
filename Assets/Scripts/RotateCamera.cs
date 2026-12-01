using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    public float rotationSpeed = 150.0f;
    private InputSystem_Actions inputActions;

    private void Awake() => inputActions = new InputSystem_Actions();
    private void OnEnable() => inputActions.Player.Enable();
    private void OnDisable() => inputActions.Player.Disable();
    private void OnDestroy() => inputActions?.Dispose();

    private void Update()
    {
        float horizontalInput = inputActions.Player.Move.ReadValue<Vector2>().x;
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
    }
}
