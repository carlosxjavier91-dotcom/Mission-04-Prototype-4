using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    [SerializeField] private float speed = 500.0f;
    [SerializeField] private float turboStrength = 20.0f;
    [SerializeField] private float turboDuration = 1.25f;
    [SerializeField] private Transform focalPoint;
    [SerializeField] private ParticleSystem turboParticle;

    public bool hasPowerup;
    public float powerupTimeRemaining { get; private set; }
    public GameObject powerupIndicator;
    public float powerUpDuration = 5.0f;

    private const float NormalStrength = 10.0f;
    private const float PowerupStrength = 25.0f;
    private InputSystem_Actions controls;
    private Rigidbody playerRb;
    private Coroutine powerupCooldown;
    private bool hasTurbo;

    private void Awake() => controls = new InputSystem_Actions();
    private void OnEnable()
    {
        controls.Player.Jump.performed += ActivateTurbo;
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Jump.performed -= ActivateTurbo;
        controls.Player.Disable();
    }
    private void OnDestroy() => controls?.Dispose();

    private void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        if (focalPoint == null)
        {
            GameObject focal = GameObject.Find("Focal Point");
            focalPoint = focal != null ? focal.transform : null;
        }
    }

    private void Update()
    {
        if (focalPoint == null || playerRb == null) return;
        float verticalInput = controls.Player.Move.ReadValue<Vector2>().y;
        playerRb.AddForce(focalPoint.forward * verticalInput * speed * Time.deltaTime);
        if (powerupIndicator != null)
            powerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);
    }

    private void ActivateTurbo(InputAction.CallbackContext context)
    {
        if (hasTurbo || focalPoint == null || playerRb == null) return;

        playerRb.AddForce(focalPoint.forward * turboStrength, ForceMode.Impulse);
        if (turboParticle != null) turboParticle.Play();
        StartCoroutine(TurboCooldown());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Powerup")) return;
        Destroy(other.gameObject);
        hasPowerup = true;
        if (powerupIndicator != null) powerupIndicator.SetActive(true);
        if (powerupCooldown != null) StopCoroutine(powerupCooldown);
        powerupCooldown = StartCoroutine(PowerupCooldown());
    }

    private IEnumerator PowerupCooldown()
    {
        powerupTimeRemaining = powerUpDuration;
        while (powerupTimeRemaining > 0.0f)
        {
            powerupTimeRemaining -= Time.deltaTime;
            yield return null;
        }

        powerupTimeRemaining = 0.0f;
        hasPowerup = false;
        if (powerupIndicator != null) powerupIndicator.SetActive(false);
        powerupCooldown = null;
    }

    private IEnumerator TurboCooldown()
    {
        hasTurbo = true;
        yield return new WaitForSeconds(turboDuration);
        hasTurbo = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.CompareTag("Enemy")) return;
        Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
        if (enemyRigidbody == null) return;
        Vector3 awayFromPlayer = (other.transform.position - transform.position).normalized;
        enemyRigidbody.AddForce(awayFromPlayer * (hasPowerup ? PowerupStrength : NormalStrength), ForceMode.Impulse);
    }
}
