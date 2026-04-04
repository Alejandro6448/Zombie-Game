using UnityEngine;

public class Bullets : MonoBehaviour
{
    // Speed of the bullet
    public float bulletSpeed = 20f;

    // Lifetime so bullets do not stay forever in the scene
    public float bulletLifetime = 10f;

    void Start()
    {
        // Move bullet forward
        GetComponent<Rigidbody>().linearVelocity = transform.forward * bulletSpeed;

        // Destroy after time
        Destroy(gameObject, bulletLifetime);
    }

    void Update()
    {
        // Move the bullet forward in the direction it is facing
        transform.Translate(Vector3.forward * bulletSpeed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // If the bullet touches an enemy, destroy the enemy
        if (other.CompareTag("Zombie"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
