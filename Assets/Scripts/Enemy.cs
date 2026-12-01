using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3.0f;
    public float fallThreshold = -10.0f;

    private Rigidbody enemyRb;
    private GameObject player;

    private void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    private void FixedUpdate()
    {
        if (player == null) return;
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * speed);
    }

    private void Update()
    {
        if (transform.position.y < fallThreshold) Destroy(gameObject);
    }
}
