using UnityEngine;

public class BellShaker : MonoBehaviour
{
    [Header("摇铃设置")]
    public KeyCode shakeKey = KeyCode.LeftShift;
    public float shakeDuration = 0.5f;
    public float shakeCooldown = 1f;
    
    [Header("虚影平台控制")]
    public float effectRadius = 10f;  // 摇铃影响范围
    
    [Header("视觉效果")]
    public float shakeAmplitude = 0.1f;
    public float shakeFrequency = 20f;
    
    [Header("音效")]
    public AudioClip shakeSound;
    
    private bool isShaking = false;
    private bool canShake = true;
    private float shakeTimer = 0f;
    private float cooldownTimer = 0f;
    private Vector3 originalPosition;
    private AudioSource audioSource;
    
    // 引用玩家角色控制器
    private People playerController;
    
    void Start()
    {
        originalPosition = transform.localPosition;
        
        // 获取或添加音频组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // 获取玩家控制器
        playerController = GetComponent<People>();
        if (playerController == null)
        {
            Debug.LogWarning("BellShaker: 未找到People组件，请确保此脚本附加到玩家对象上");
        }
    }
    
    void Update()
    {
        HandleInput();
        UpdateShakeEffect();
        UpdateCooldown();
    }
    
    void HandleInput()
    {
        // 检查摇铃输入
        if (Input.GetKeyDown(shakeKey) && canShake && !isShaking)
        {
            StartShaking();
        }
    }
    
    void UpdateShakeEffect()
    {
        if (!isShaking) return;
        
        shakeTimer += Time.deltaTime;
        
        // 摇铃视觉效果
        float shakeOffset = Mathf.Sin(Time.time * shakeFrequency) * shakeAmplitude;
        Vector3 shakePosition = originalPosition + new Vector3(shakeOffset, shakeOffset * 0.5f, 0f);
        transform.localPosition = shakePosition;
        
        // 检查摇铃是否结束
        if (shakeTimer >= shakeDuration)
        {
            StopShaking();
        }
    }
    
    void UpdateCooldown()
    {
        if (!canShake)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= shakeCooldown)
            {
                canShake = true;
                cooldownTimer = 0f;
            }
        }
    }
    
    void StartShaking()
    {
        isShaking = true;
        shakeTimer = 0f;
        
        Debug.Log("开始摇铃!");
        
        // 播放音效
        if (audioSource != null && shakeSound != null)
        {
            audioSource.PlayOneShot(shakeSound);
        }
        
        // 触发虚影平台状态切换
        ToggleGhostPlatforms();
        
        // 可以在这里添加粒子效果或其他视觉反馈
    }
    
    void StopShaking()
    {
        isShaking = false;
        canShake = false;  // 进入冷却
        
        // 重置位置
        transform.localPosition = originalPosition;
        
        Debug.Log("摇铃结束");
    }
    
    void ToggleGhostPlatforms()
    {
        // 找到影响范围内的所有虚影平台
        GhostPlatform[] allGhostPlatforms = FindObjectsOfType<GhostPlatform>();
        
        int affectedCount = 0;
        
        foreach (GhostPlatform platform in allGhostPlatforms)
        {
            float distance = Vector2.Distance(transform.position, platform.transform.position);
            
            if (distance <= effectRadius)
            {
                platform.ToggleState();
                affectedCount++;
            }
        }
        
        Debug.Log($"摇铃影响了 {affectedCount} 个虚影平台");
    }
    
    public bool CanShake()
    {
        return canShake && !isShaking;
    }
    
    public bool IsShaking()
    {
        return isShaking;
    }
    
    public void ForceStopShaking()
    {
        if (isShaking)
        {
            StopShaking();
        }
    }
    
    // 设置摇铃参数的公共方法
    public void SetShakeParameters(float duration, float cooldown, float radius)
    {
        shakeDuration = duration;
        shakeCooldown = cooldown;
        effectRadius = radius;
    }
    
    void OnDrawGizmosSelected()
    {
        // 可视化摇铃影响范围
        Gizmos.color = isShaking ? Color.yellow : new Color(1f, 1f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, effectRadius);
        
        // 显示摇铃状态
        if (Application.isPlaying)
        {
            if (isShaking)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(transform.position + Vector3.up * 2f, Vector3.one * 0.5f);
            }
            else if (!canShake)
            {
                // 显示冷却进度
                Gizmos.color = Color.blue;
                float cooldownProgress = cooldownTimer / shakeCooldown;
                Gizmos.DrawWireSphere(transform.position + Vector3.up * 3f, cooldownProgress);
            }
        }
    }
    
    // 在Inspector中显示当前状态
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        
        // 仅在调试模式下显示UI
        if (Debug.isDebugBuild)
        {
            string status = "";
            if (isShaking)
            {
                status = "摇铃中...";
            }
            else if (!canShake)
            {
                float remainingCooldown = shakeCooldown - cooldownTimer;
                status = $"冷却中: {remainingCooldown:F1}s";
            }
            else
            {
                status = "可以摇铃 (按住 Shift)";
            }
            
            GUI.Label(new Rect(10, 10, 200, 20), status);
        }
    }
}