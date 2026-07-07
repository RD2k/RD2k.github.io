using UnityEngine;

public class GravityInverter : MonoBehaviour
{
    public float gravityStrength = 3f;

    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityStrength;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && isGrounded)
        {
            rb.gravityScale = -rb.gravityScale;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        isGrounded = true;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }
}