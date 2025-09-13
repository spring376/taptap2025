using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class People : MonoBehaviour
{
    [Header("移动参数")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;  // 增加跳跃力，让跳跃更有力
    public float fallMultiplier = 2.5f;  // 下落加速倍数，让下落更快
    public float lowJumpMultiplier = 2f;  // 短跳倍数，松开按键时快速下落
    `
    [Header("��ؼ��")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpPressed;
    private bool isJumping = false;  // 是否正在跳跃

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    void Update()
    {
        // A / D �ƶ�
        if (Input.GetKey(KeyCode.A)) moveInput = -1f;
        else if (Input.GetKey(KeyCode.D)) moveInput = 1f;
        else moveInput = 0f;

        // W 跳跃
        if (Input.GetKeyDown(KeyCode.W) && IsGrounded())
        {
            jumpPressed = true;
            isJumping = true;
        }
        
        // 松开W键时，如果正在上升，就减少上升速度（实现短跳）
        if (Input.GetKeyUp(KeyCode.W))
        {
            if (rb.velocity.y > 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
            }
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        if (jumpPressed)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpPressed = false;
        }
        
        // 改进重力控制，让跳跃感觉更真实
        if (rb.velocity.y < 0)
        {
            // 下落时增加重力，让下落更快
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
            isJumping = false;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.W))
        {
            // 不按跳跃键时，增加重力让短跳更明显
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
        
        // 检查是否落地
        if (IsGrounded() && rb.velocity.y <= 0)
        {
            isJumping = false;
        }
    }

    bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
