using UnityEngine;

public class death : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Zombie")) {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
