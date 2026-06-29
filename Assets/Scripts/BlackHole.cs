using UnityEngine;

public class BlackHole : MonoBehaviour
{
    [SerializeField] float pullRadius = 5f;
    [SerializeField] float pullForce = 10f;
    PlayerHealth health;

    private void Awake()
    {
        health = FindAnyObjectByType<PlayerHealth>();
    }

    private void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, pullRadius);

        foreach (Collider2D collider in colliders)
        {
            Rigidbody2D rb = collider.attachedRigidbody;
            if (rb != null && rb.gameObject != gameObject)
            {
                Vector2 direction = (Vector2)transform.position - rb.position;
                float distance = direction.magnitude;
                float force = pullForce * (1 - distance / pullRadius);
                rb.AddForce(direction.normalized * force);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("player is in");
            health.health -= 100;
        }
    }

}
