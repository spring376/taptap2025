using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class GhostPlatform : MonoBehaviour
{
    [Header("平台状态")]
    public bool startAsGhost = true;  // 初始是否为虚影状态
    
    [Header("视觉设置")]
    public Color solidColor = Color.white;
    public Color ghostColor = new Color(1f, 1f, 1f, 0.3f);
    public float transitionSpeed = 5f;  // 状态切换速度
    
    [Header("音效")]
    public AudioClip activateSound;
    public AudioClip deactivateSound;
    
    private bool isGhost;
    private Collider2D platformCollider;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    
    // 状态切换动画
    private bool isTransitioning = false;
    private float transitionProgress = 0f;
    private Color targetColor;
    
    public bool IsGhost { get { return isGhost; } }
    
    void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // 获取或添加音频组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    void Start()
    {
        // 设置初始状态
        isGhost = startAsGhost;
        ApplyStateImmediate();
    }
    
    void Update()
    {
        UpdateTransition();
    }
    
    void UpdateTransition()
    {
        if (!isTransitioning) return;
        
        transitionProgress += Time.deltaTime * transitionSpeed;
        
        if (transitionProgress >= 1f)
        {
            // 转换完成
            transitionProgress = 1f;
            isTransitioning = false;
        }
        
        // 更新颜色
        Color currentColor = Color.Lerp(spriteRenderer.color, targetColor, transitionProgress);
        spriteRenderer.color = currentColor;
    }
    
    public void ToggleState()
    {
        SetGhostState(!isGhost);
    }
    
    public void SetGhostState(bool ghostState)
    {
        if (isGhost == ghostState) return;  // 状态没有改变
        
        isGhost = ghostState;
        StartTransition();
        
        Debug.Log($"虚影平台状态切换: {(isGhost ? "虚影" : "实体")}");
    }
    
    void StartTransition()
    {
        isTransitioning = true;
        transitionProgress = 0f;
        
        // 设置目标颜色
        targetColor = isGhost ? ghostColor : solidColor;
        
        // 立即更新碰撞器状态
        UpdateColliderState();
        
        // 播放音效
        PlayStateChangeSound();
    }
    
    void UpdateColliderState()
    {
        if (isGhost)
        {
            // 虚影状态：无碰撞
            platformCollider.enabled = false;
        }
        else
        {
            // 实体状态：有碰撞
            platformCollider.enabled = true;
        }
    }
    
    void ApplyStateImmediate()
    {
        // 立即应用状态，不使用动画
        UpdateColliderState();
        
        Color currentColor = isGhost ? ghostColor : solidColor;
        spriteRenderer.color = currentColor;
    }
    
    void PlayStateChangeSound()
    {
        if (audioSource == null) return;
        
        AudioClip soundToPlay = isGhost ? deactivateSound : activateSound;
        if (soundToPlay != null)
        {
            audioSource.PlayOneShot(soundToPlay);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 虚影状态下，玩家可以穿过
        if (isGhost && other.CompareTag("Player"))
        {
            Debug.Log("玩家穿过虚影平台");
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // 实体状态下，玩家踩到平台
        if (!isGhost && collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("玩家踩到实体平台");
        }
    }
    
    // 外部调用的状态查询方法
    public bool CanPlayerStandOn()
    {
        return !isGhost && platformCollider.enabled;
    }
    
    public bool IsTransitioning()
    {
        return isTransitioning;
    }
    
    // 强制设置状态（不使用动画）
    public void ForceSetState(bool ghostState)
    {
        isGhost = ghostState;
        isTransitioning = false;
        ApplyStateImmediate();
    }
    
    // 获取当前透明度（用于外部检查）
    public float GetCurrentAlpha()
    {
        return spriteRenderer != null ? spriteRenderer.color.a : 1f;
    }
    
    void OnDrawGizmosSelected()
    {
        // 可视化平台状态
        Gizmos.color = isGhost ? Color.cyan : Color.green;
        
        Vector3 size = Vector3.one;
        if (platformCollider is BoxCollider2D boxCollider)
        {
            size = new Vector3(boxCollider.size.x, boxCollider.size.y, 1f);
        }
        
        if (isGhost)
        {
            // 虚影状态：绘制线框
            Gizmos.DrawWireCube(transform.position, size);
        }
        else
        {
            // 实体状态：绘制实心
            Gizmos.DrawCube(transform.position, size);
        }
        
        // 显示状态文字
        if (Application.isPlaying)
        {
            Vector3 labelPos = transform.position + Vector3.up * 2f;
            
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(labelPos, isGhost ? "虚影" : "实体");
            #endif
        }
        
        // 显示转换进度
        if (isTransitioning)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.5f, transitionProgress);
        }
    }
    
    // 在Inspector中显示当前状态
    void OnValidate()
    {
        // 编辑器中预览颜色
        if (spriteRenderer != null && !Application.isPlaying)
        {
            Color previewColor = startAsGhost ? ghostColor : solidColor;
            spriteRenderer.color = previewColor;
        }
    }
}