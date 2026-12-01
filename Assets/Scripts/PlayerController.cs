using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float playerSpeed = 150.0f;
    public float powerupStrength = 15.0f;
    public float powerupDuration = 7.0f;
    public bool hasPowerup;
    public float powerupTimeRemaining { get; private set; }
    public GameObject powerupIndicator;
    public Transform focalPoint;

    private Rigidbody playerRb;
    private InputSystem_Actions inputActions;
    private Coroutine powerupCountdown;
    private float forwardInput;

    private void Awake()
    {
        playerRb = GetComponent<Rigidbody>();
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable() => inputActions.Player.Enable();
    private void OnDisable() => inputActions.Player.Disable();
    private void OnDestroy() => inputActions?.Dispose();

    private void Update()
    {
        forwardInput = inputActions.Player.Move.ReadValue<Vector2>().y;
        if (powerupIndicator != null)
            powerupIndicator.transform.position = transform.position + Vector3.down * 0.5f;
    }

    private void FixedUpdate()
    {
        if (focalPoint != null)
            playerRb.AddForce(focalPoint.forward * forwardInput * playerSpeed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Powerup")) return;
        Destroy(other.gameObject);
        hasPowerup = true;
        if (powerupIndicator != null) powerupIndicator.SetActive(true);
        if (powerupCountdown != null) StopCoroutine(powerupCountdown);
        powerupCountdown = StartCoroutine(PowerupCountdownRoutine());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasPowerup || !collision.gameObject.CompareTag("Enemy")) return;
        Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();
        if (enemyRb == null) return;
        Vector3 awayFromPlayer = (collision.transform.position - transform.position).normalized;
        enemyRb.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
    }

    private IEnumerator PowerupCountdownRoutine()
    {
        powerupTimeRemaining = powerupDuration;
        while (powerupTimeRemaining > 0.0f)
        {
            powerupTimeRemaining -= Time.deltaTime;
            yield return null;
        }

        powerupTimeRemaining = 0.0f;
        hasPowerup = false;
        if (powerupIndicator != null) powerupIndicator.SetActive(false);
        powerupCountdown = null;
    }
}
