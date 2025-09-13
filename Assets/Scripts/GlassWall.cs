using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GlassWall : MonoBehaviour
{
    [Header("破坏设置")]
    public bool canBeDestroyed = true;
    public float health = 1f;  // 需要多少次音浪击中才能破坏
    
    [Header("视觉效果")]
    public Color normalColor = Color.white;
    public Color damagedColor = Color.red;
    public GameObject[] crackEffects;  // 裂痕预制体数组
    public GameObject breakEffectPrefab;  // 破碎特效预制体
    
    [Header("音效")]
    public AudioClip hitSound;
    public AudioClip breakSound;
    
    [Header("碎片设置")]
    public GameObject fragmentPrefab;  // 碎片预制体
    public int fragmentCount = 8;  // 生成碎片数量
    public float fragmentForce = 5f;  // 碎片飞散力度
    
    private float currentHealth;
    private SpriteRenderer spriteRenderer;
    private Collider2D wallCollider;
    private AudioSource audioSource;
    private bool isDestroyed = false;
    
    // 裂痕效果管理
    private GameObject[] activeCracks;
    private int currentCrackLevel = 0;
    
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        wallCollider = GetComponent<Collider2D>();
        
        // 获取或添加音频组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    
    void Start()
    {
        currentHealth = health;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
        
        // 初始化裂痕数组
        if (crackEffects != null && crackEffects.Length > 0)
        {
            activeCracks = new GameObject[crackEffects.Length];
        }
        
        // 确保墙体有标签或层级
        if (gameObject.tag == "Untagged")
        {
            gameObject.tag = "Wall";
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是否被硬音浪击中
        HardWave hardWave = other.GetComponent<HardWave>();
        if (hardWave != null)
        {
            TakeDamage(1f);
            return;
        }
        
        // 也可以被其他破坏性物体击中
        if (other.CompareTag("Destructive"))
        {
            TakeDamage(1f);
        }
    }
    
    public void TakeDamage(float damage)
    {
        if (isDestroyed || !canBeDestroyed) return;
        
        currentHealth -= damage;
        
        Debug.Log($"玻璃墙受到伤害! 剩余血量: {currentHealth}/{health}");
        
        // 播放受击音效
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
        
        // 更新视觉效果
        UpdateVisualDamage();
        
        // 检查是否应该破坏
        if (currentHealth <= 0)
        {
            DestroyWall();
        }
    }
    
    void UpdateVisualDamage()
    {
        if (spriteRenderer == null) return;
        
        // 根据损伤程度改变颜色
        float damageRatio = 1f - (currentHealth / health);
        Color currentColor = Color.Lerp(normalColor, damagedColor, damageRatio);
        spriteRenderer.color = currentColor;
        
        // 显示裂痕效果
        ShowCrackEffect(damageRatio);
    }
    
    void ShowCrackEffect(float damageRatio)
    {
        if (crackEffects == null || crackEffects.Length == 0) return;
        
        // 计算应该显示的裂痕等级
        int targetCrackLevel = Mathf.FloorToInt(damageRatio * crackEffects.Length);
        targetCrackLevel = Mathf.Clamp(targetCrackLevel, 0, crackEffects.Length - 1);
        
        // 如果裂痕等级有变化，更新显示
        if (targetCrackLevel != currentCrackLevel)
        {
            // 隐藏之前的裂痕
            if (currentCrackLevel >= 0 && currentCrackLevel < activeCracks.Length && activeCracks[currentCrackLevel] != null)
            {
                Destroy(activeCracks[currentCrackLevel]);
            }
            
            // 显示新的裂痕
            if (targetCrackLevel >= 0 && targetCrackLevel < crackEffects.Length && crackEffects[targetCrackLevel] != null)
            {
                activeCracks[targetCrackLevel] = Instantiate(crackEffects[targetCrackLevel], transform.position, transform.rotation, transform);
            }
            
            currentCrackLevel = targetCrackLevel;
        }
    }
    
    void DestroyWall()
    {
        if (isDestroyed) return;
        isDestroyed = true;
        
        Debug.Log("玻璃墙被破坏!");
        
        // 播放破坏音效
        if (audioSource != null && breakSound != null)
        {
            // 在破坏位置播放音效，这样即使对象被销毁也能听到
            AudioSource.PlayClipAtPoint(breakSound, transform.position);
        }
        
        // 生成破坏特效
        CreateBreakEffect();
        
        // 生成碎片
        CreateFragments();
        
        // 禁用碰撞器和渲染器
        wallCollider.enabled = false;
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = false;
        }
        
        // 延迟销毁对象，确保特效和音效能播放
        Destroy(gameObject, 2f);
    }
    
    void CreateBreakEffect()
    {
        if (breakEffectPrefab != null)
        {
            GameObject effect = Instantiate(breakEffectPrefab, transform.position, transform.rotation);
            
            // 设置特效自动销毁
            Destroy(effect, 5f);
        }
    }
    
    void CreateFragments()
    {
        if (fragmentPrefab == null) return;
        
        for (int i = 0; i < fragmentCount; i++)
        {
            // 在墙体周围随机位置生成碎片
            Vector2 offset = Random.insideUnitCircle * 0.5f;
            Vector3 fragmentPosition = transform.position + (Vector3)offset;
            
            GameObject fragment = Instantiate(fragmentPrefab, fragmentPosition, Random.rotation);
            
            // 给碎片添加随机力
            Rigidbody2D fragmentRb = fragment.GetComponent<Rigidbody2D>();
            if (fragmentRb != null)
            {
                Vector2 randomDirection = Random.insideUnitCircle.normalized;
                fragmentRb.AddForce(randomDirection * fragmentForce, ForceMode2D.Impulse);
                
                // 添加随机旋转
                fragmentRb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);
            }
            
            // 碎片自动消失
            Destroy(fragment, Random.Range(3f, 6f));
        }
    }
    
    // 外部调用的方法
    public bool IsDestroyed()
    {
        return isDestroyed;
    }
    
    public float GetHealthRatio()
    {
        return currentHealth / health;
    }
    
    public void RepairWall()
    {
        if (isDestroyed) return;
        
        currentHealth = health;
        
        // 清除裂痕
        ClearAllCracks();
        
        // 重置颜色
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
        
        Debug.Log("玻璃墙已修复");
    }
    
    void ClearAllCracks()
    {
        if (activeCracks == null) return;
        
        foreach (GameObject crack in activeCracks)
        {
            if (crack != null)
            {
                Destroy(crack);
            }
        }
        
        currentCrackLevel = 0;
    }
    
    void OnDrawGizmosSelected()
    {
        // 可视化墙体状态
        if (isDestroyed)
        {
            Gizmos.color = Color.red;
        }
        else
        {
            float healthRatio = Application.isPlaying ? (currentHealth / health) : 1f;
            Gizmos.color = Color.Lerp(Color.red, Color.green, healthRatio);
        }
        
        // 绘制墙体轮廓
        if (wallCollider is BoxCollider2D boxCollider)
        {
            Gizmos.DrawWireCube(transform.position, boxCollider.size);
        }
        else
        {
            Gizmos.DrawWireCube(transform.position, Vector3.one);
        }
        
        // 显示血量信息
        if (Application.isPlaying)
        {
            Vector3 labelPos = transform.position + Vector3.up * 2f;
            
            #if UNITY_EDITOR
            string healthText = isDestroyed ? "已破坏" : $"血量: {currentHealth:F1}/{health}";
            UnityEditor.Handles.Label(labelPos, healthText);
            #endif
        }
    }
}