using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SoftWave : MonoBehaviour
{
    [Header("弹跳属性")]
    public float bounceForce = 15f;
    public float bounceRadius = 2f;
    public float lifeTime = 25f;
    
    [Header("视觉效果")]
    public Color normalColor = new Color(1f, 1f, 1f, 0.6f);
    public Color activeColor = new Color(0f, 1f, 1f, 0.8f);
    public float pulseSpeed = 2f;
    
    [Header("弹跳设置")]
    public bool canBounceMultipleTimes = true;
    public float bounceCooldown = 0.5f;
    
    private Bell sourceBell;
    private SpriteRenderer spriteRenderer;
    private Collider2D bounceCollider;
    private float currentTime = 0f;
    private float lastBounceTime = 0f;
    
    public Bell SourceBell { get { return sourceBell; } }
    
    void Awake()
    {
        bounceCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // 设置为触发器，不阻挡玩家移动
        bounceCollider.isTrigger = true;
        
        // 如果是圆形碰撞器，设置合适的半径
        if (bounceCollider is CircleCollider2D circleCollider)
        {
            circleCollider.radius = bounceRadius;
        }
    }
    
    void Start()
    {
        // 设置初始外观
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
        
        // 设置初始大小
        transform.localScale = Vector3.one * bounceRadius;
    }
    
    void Update()
    {
        // 生命周期管理
        currentTime += Time.deltaTime;
        
        if (currentTime >= lifeTime)
        {
            DestroySoftWave();
            return;
        }
        
        // 脉冲动画效果
        UpdateVisualEffects();
    }
    
    void UpdateVisualEffects()
    {
        if (spriteRenderer == null) return;
        
        // 计算脉冲效果
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * pulseSpeed);
        
        // 根据剩余生命时间调整透明度
        float lifeRatio = 1f - (currentTime / lifeTime);
        
        // 设置颜色和透明度
        Color currentColor = Color.Lerp(normalColor, activeColor, pulse);
        currentColor.a *= lifeRatio;
        spriteRenderer.color = currentColor;
        
        // 轻微的大小变化
        float scaleMultiplier = 1f + pulse * 0.1f;
        transform.localScale = Vector3.one * bounceRadius * scaleMultiplier;
    }
    
    public void Initialize(Bell bell)
    {
        sourceBell = bell;
        Debug.Log("软音浪初始化完成");
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是否可以弹跳
        if (!CanBounce()) return;
        
        // 检查是否是玩家
        if (other.CompareTag("Player"))
        {
            BouncePlayer(other.gameObject);
        }
    }
    
    bool CanBounce()
    {
        // 检查冷却时间
        if (!canBounceMultipleTimes && lastBounceTime > 0f) return false;
        if (Time.time - lastBounceTime < bounceCooldown) return false;
        
        return true;
    }
    
    void BouncePlayer(GameObject player)
    {
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null) return;
        
        // 重置玩家的垂直速度，然后施加向上的力
        Vector2 currentVelocity = playerRb.velocity;
        currentVelocity.y = 0f;  // 重置垂直速度
        playerRb.velocity = currentVelocity;
        
        // 施加弹跳力
        playerRb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        
        // 记录弹跳时间
        lastBounceTime = Time.time;
        
        // 播放弹跳效果
        PlayBounceEffect();
        
        Debug.Log($"玩家被软音浪弹跳! 弹跳力: {bounceForce}");
    }
    
    void PlayBounceEffect()
    {
        // 弹跳时的视觉反馈
        if (spriteRenderer != null)
        {
            // 瞬间变亮
            spriteRenderer.color = activeColor;
        }
        
        // 大小变化效果
        StartCoroutine(BounceScaleEffect());
        
        // 这里可以添加音效播放
        // AudioSource.PlayClipAtPoint(bounceSound, transform.position);
    }
    
    System.Collections.IEnumerator BounceScaleEffect()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 bounceScale = originalScale * 1.3f;
        
        // 放大
        float duration = 0.1f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(originalScale, bounceScale, t);
            yield return null;
        }
        
        // 缩回
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(bounceScale, originalScale, t);
            yield return null;
        }
        
        transform.localScale = originalScale;
    }
    
    public void ExtendLifeTime(float additionalTime)
    {
        lifeTime += additionalTime;
        Debug.Log($"软音浪生命周期延长 {additionalTime} 秒");
    }
    
    public void ForceDestroy()
    {
        Debug.Log("软音浪被强制销毁");
        Destroy(gameObject);
    }
    
    void DestroySoftWave()
    {
        Debug.Log("软音浪生命周期结束");
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        // 可视化弹跳范围
        Gizmos.color = new Color(0f, 1f, 1f, 0.3f);
        Gizmos.DrawSphere(transform.position, bounceRadius);
        
        // 可视化弹跳力方向
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, Vector3.up * (bounceForce * 0.1f));
        
        // 显示剩余生命时间（运行时）
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            float remainingLife = lifeTime - currentTime;
            float lifeRatio = remainingLife / lifeTime;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 3f, lifeRatio * 2f);
        }
    }
}