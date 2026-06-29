using UnityEngine;

public class ParticleSystemPlay : MonoBehaviour
{
    [SerializeField] ParticleSystem redBlood;

    private void Start()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ParticleSystem particles = Instantiate(redBlood, transform.position, Quaternion.identity);

            if (particles != null)
            {
                Destroy(particles.gameObject, 3f);
            }
            else
            {
                Destroy(particles.gameObject, 3f);
            }

                gameObject.SetActive(false);
        }
    }
}
