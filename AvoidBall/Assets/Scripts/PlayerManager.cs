using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed = 5.0f;
    private Rigidbody rb;
    private Vector3 move;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame

    void Update()
    {
        move = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            move.z += 1;

        if (Input.GetKey(KeyCode.S))
            move.z -= 1;

        if (Input.GetKey(KeyCode.A))
            move.x -= 1;

        if (Input.GetKey(KeyCode.D))
            move.x += 1;

        move = move.normalized;
    }
    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(x, 0, z).normalized;

        rb.linearVelocity = new Vector3(
            move.x * speed,
            rb.linearVelocity.y,
            move.z * speed
            );
    }
}
