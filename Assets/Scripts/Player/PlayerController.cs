using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Moviment")]
    public float velocity = 5f;
    public float runSpeed = 9f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundRadius = 0.2f;
    public LayerMask layerGround;

    private Rigidbody2D rb;
    private bool inGround;
    private float horizontalInput;
    private bool isRunning;

    private float currentScaleX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentScaleX = transform.localScale.x;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetButtonDown("Jump"))
        {
            if (inGround)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                AudioManager.instance.PlaySFX("jump");
            }
        }



        if (horizontalInput > 0)
            transform.localScale = new Vector3(currentScaleX, currentScaleX, currentScaleX);

        else if (horizontalInput < 0)
            transform.localScale = new Vector3(-currentScaleX, currentScaleX, currentScaleX);
    }

    void FixedUpdate()
    {
        inGround = Physics2D.OverlapCircle(groundCheck.position, groundRadius, layerGround);

        float vel = isRunning ? runSpeed : velocity;

        rb.linearVelocity = new Vector2(horizontalInput * vel, rb.linearVelocity.y);
    }

}
