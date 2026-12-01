using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public float speed = 1.0f;
    [SerializeField] private Transform playerGoal;
    private Rigidbody enemyRb;

    private void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        if (playerGoal == null)
        {
            GameObject goal = GameObject.Find("Player Goal");
            playerGoal = goal != null ? goal.transform : null;
        }
    }

    private void FixedUpdate()
    {
        if (enemyRb == null || playerGoal == null) return;
        Vector3 direction = (playerGoal.position - transform.position).normalized;
        enemyRb.AddForce(direction * speed);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name == "Player Goal") Destroy(gameObject);
    }
}
