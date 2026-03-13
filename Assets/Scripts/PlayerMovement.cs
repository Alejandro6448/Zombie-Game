using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

public class PlayerMovement: MonoBehaviour
{
    public float moveSpeed = 8f;
    private Rigidbody rb;

    float horizontal;
    float vertical;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
    }
    void FixedUpdate()
    {
        Vector3 movement = new Vector3(horizontal, 0f, vertical);
        rb.linearVelocity = movement * moveSpeed;
    }
}
