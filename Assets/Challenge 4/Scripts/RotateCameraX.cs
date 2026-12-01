using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCameraX : MonoBehaviour
{
    [SerializeField] private float speed = 200.0f;
    public GameObject player;
    private InputSystem_Actions controls;

    private void Awake() => controls = new InputSystem_Actions();
    private void OnEnable() => controls.Player.Enable();
    private void OnDisable() => controls.Player.Disable();
    private void OnDestroy() => controls?.Dispose();

    private void Update()
    {
        float horizontalInput = controls.Player.Move.ReadValue<Vector2>().x;
        transform.Rotate(Vector3.up, horizontalInput * speed * Time.deltaTime);
        if (player != null) transform.position = player.transform.position;
    }
}
