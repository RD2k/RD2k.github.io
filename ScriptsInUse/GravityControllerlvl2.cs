using UnityEngine;

public class GravityControllerLvl2 : MonoBehaviour
{
    [Header("Normal Gravity")]
    public float gravityStrength = 3f;

    [Header("Activation")]
    public SpriteRenderer[] triggers;
    private bool[] triggerUsed;

    [Header("Horizontal Gravity")]
    public float horizontalSpeed = -5f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool horizontalMode = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityStrength;

        if (triggers != null)
        {
            triggerUsed = new bool[triggers.Length];
        }
    }

    void Update()
    {
        // Original gravity flip before activation
        if (!horizontalMode && Input.GetKeyDown(KeyCode.G) && isGrounded)
        {
            rb.gravityScale = -rb.gravityScale;
        }

        CheckTriggers();
    }

    void CheckTriggers()
    {
        if (triggers == null) return;

        Vector3 pos = transform.position;

        for (int i = 0; i < triggers.Length; i++)
        {
            var trigger = triggers[i];
            if (trigger == null || triggerUsed[i]) continue;

            Bounds b = trigger.bounds;
            bool inside = pos.x >= b.min.x && pos.x <= b.max.x &&
                          pos.y >= b.min.y && pos.y <= b.max.y;

            if (inside)
            {
                if (!horizontalMode)
                {
                    horizontalMode = true;
                    rb.gravityScale = 0;
                }
                else
                {
                    horizontalSpeed = -horizontalSpeed;
                }

                triggerUsed[i] = true;
                return;
            }
        }
    }

    void FixedUpdate()
    {
        // Constant push once activated — no homing toward any specific point.
        if (horizontalMode)
        {
            rb.linearVelocity = new Vector2(horizontalSpeed, rb.linearVelocity.y);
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