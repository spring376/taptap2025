using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HardWave : MonoBehaviour
{
    [Header("平台属性")]
    public float lifeTime = 30f;  // 平台存在时间
    public float fadeTime = 3f;   // 消失前闪烁时间
    
    [Header("视觉效果")]
    public Color normalColor = Color.white;
    public Color fadeColor = Color.red;
    
    private Bell sourceBell;
    private SpriteRenderer spriteRenderer;
    private Collider2D platformCollider;
    private float currentTime = 0f;
    private bool isFading = false;
    
    public Bell SourceBell { get { return sourceBell; } }
    
    void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // 确保碰撞器不是触发器（玩家可以站在上面）
        platformCollider.isTrigger = false;
    }
    
    void Start()
    {
        // 设置初始颜色
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
    }
    
    void Update()
    {
        // 生命周期管理
        currentTime += Time.deltaTime;
        
        if (!isFading && currentTime >= lifeTime - fadeTime)
        {
            StartFading();
        }
        
        if (currentTime >= lifeTime)
        {
            DestroyPlatform();
        }
        
        // 闪烁效果
        if (isFading && spriteRenderer != null)
        {
            float fadeProgress = (currentTime - (lifeTime - fadeTime)) / fadeTime;
            float blinkSpeed = 5f;
            float alpha = Mathf.Lerp(1f, 0.3f, fadeProgress) * (0.5f + 0.5f * Mathf.Sin(Time.time * blinkSpeed));
            
            Color currentColor = Color.Lerp(normalColor, fadeColor, fadeProgress);
            currentColor.a = alpha;
            spriteRenderer.color = currentColor;
        }
    }
    
    public void Initialize(Bell bell, float length)
    {
        sourceBell = bell;
        
        // 根据长度调整碰撞器大小
        if (platformCollider is BoxCollider2D boxCollider)
        {
            Vector2 size = boxCollider.size;
            size.x = length;
            boxCollider.size = size;
        }
        
        Debug.Log($"硬音浪平台初始化，长度: {length}");
    }
    
    void StartFading()
    {
        isFading = true;
        Debug.Log("硬音浪平台开始消失");
    }
    
    void DestroyPlatform()
    {
        Debug.Log("硬音浪平台已消失");
        Destroy(gameObject);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 玩家踩到平台时的反馈
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("玩家踩到硬音浪平台");
            
            // 可以在这里添加音效或粒子效果
        }
    }
    
    void OnCollisionStay2D(Collision2D collision)
    {
        // 玩家在平台上时的持续效果
        if (collision.gameObject.CompareTag("Player"))
        {
            // 确保平台稳定支撑玩家
        }
    }
    
    public void ExtendLifeTime(float additionalTime)
    {
        lifeTime += additionalTime;
        Debug.Log($"硬音浪平台生命周期延长 {additionalTime} 秒");
    }
    
    public void ForceDestroy()
    {
        // 立即销毁平台（比如铃铛被回收时）
        if (sourceBell != null)
        {
            Debug.Log("硬音浪平台被强制销毁");
        }
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        // 可视化平台范围
        Gizmos.color = Color.blue;
        
        if (platformCollider is BoxCollider2D boxCollider)
        {
            Gizmos.DrawWireCube(transform.position, boxCollider.size);
        }
        else
        {
            Gizmos.DrawWireCube(transform.position, Vector3.one);
        }
        
        // 显示剩余生命时间
        if (Application.isPlaying)
        {
            Gizmos.color = isFading ? Color.red : Color.green;
            float remainingLife = lifeTime - currentTime;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, remainingLife / lifeTime);
        }
    }
}