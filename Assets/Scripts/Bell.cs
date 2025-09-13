using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Bell : MonoBehaviour
{
    [Header("投掷参数")]
    public float throwForce = 15f;
    public float maxThrowDistance = 10f;
    
    [Header("音浪生成")]
    public GameObject hardWavePrefab;
    public GameObject softWavePrefab;
    public LayerMask obstacleLayer;
    
    [Header("状态")]
    public bool isFixed = false;
    public bool canGenerateWaves = false;
    
    private Rigidbody2D rb;
    private Collider2D col;
    private Vector3 originalPosition;
    private bool isThrown = false;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        originalPosition = transform.position;
    }
    
    void Start()
    {
        // 初始状态：铃铛可以被拾取
        rb.isKinematic = true;
        canGenerateWaves = false;
    }
    
    public void ThrowBell(Vector2 direction, float force)
    {
        if (isFixed) return;
        
        // 设置为物理模拟状态
        rb.isKinematic = false;
        isThrown = true;
        
        // 施加投掷力
        Vector2 throwDirection = direction.normalized;
        rb.AddForce(throwDirection * force, ForceMode2D.Impulse);
        
        Debug.Log("铃铛被投掷!");
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isThrown) return;
        
        // 铃铛落地后固定
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") || 
            collision.gameObject.CompareTag("Ground"))
        {
            FixBell();
        }
    }
    
    void FixBell()
    {
        // 固定铃铛
        rb.isKinematic = true;
        rb.velocity = Vector2.zero;
        isFixed = true;
        canGenerateWaves = true;
        
        Debug.Log("铃铛已固定，可以生成音浪!");
        
        // 立即生成一次音浪
        GenerateWaves();
    }
    
    public void GenerateWaves()
    {
        if (!canGenerateWaves) return;
        
        // 向左右两个方向生成硬音浪
        GenerateHardWave(Vector2.left);
        GenerateHardWave(Vector2.right);
        
        // 在铃铛位置生成软音浪
        GenerateSoftWave();
        
        Debug.Log("音浪已生成!");
    }
    
    void GenerateHardWave(Vector2 direction)
    {
        // 使用射线检测障碍物
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, maxThrowDistance, obstacleLayer);
        
        float waveLength = hit.collider != null ? hit.distance : maxThrowDistance;
        
        if (hardWavePrefab != null)
        {
            // 计算音浪平台的位置和大小
            Vector3 wavePosition = transform.position + (Vector3)(direction * waveLength * 0.5f);
            GameObject wave = Instantiate(hardWavePrefab, wavePosition, Quaternion.identity);
            
            // 设置平台长度
            wave.transform.localScale = new Vector3(waveLength, wave.transform.localScale.y, 1f);
            
            // 添加HardWave脚本组件
            HardWave hardWave = wave.GetComponent<HardWave>();
            if (hardWave == null)
            {
                hardWave = wave.AddComponent<HardWave>();
            }
            hardWave.Initialize(this, waveLength);
        }
    }
    
    void GenerateSoftWave()
    {
        if (softWavePrefab != null)
        {
            GameObject softWave = Instantiate(softWavePrefab, transform.position, Quaternion.identity);
            
            // 添加SoftWave脚本组件
            SoftWave soft = softWave.GetComponent<SoftWave>();
            if (soft == null)
            {
                soft = softWave.AddComponent<SoftWave>();
            }
            soft.Initialize(this);
        }
    }
    
    public void RecallBell()
    {
        if (!isFixed) return;
        
        // 回收铃铛，清除所有相关的音浪
        ClearAllWaves();
        
        // 重置铃铛状态
        isFixed = false;
        canGenerateWaves = false;
        isThrown = false;
        rb.isKinematic = true;
        
        // 回到玩家身边（这里简化为回到原点，实际应该回到玩家位置）
        transform.position = originalPosition;
        
        Debug.Log("铃铛已回收!");
    }
    
    void ClearAllWaves()
    {
        // 找到所有相关的音浪并销毁
        HardWave[] hardWaves = FindObjectsOfType<HardWave>();
        foreach (HardWave wave in hardWaves)
        {
            if (wave.SourceBell == this)
            {
                Destroy(wave.gameObject);
            }
        }
        
        SoftWave[] softWaves = FindObjectsOfType<SoftWave>();
        foreach (SoftWave wave in softWaves)
        {
            if (wave.SourceBell == this)
            {
                Destroy(wave.gameObject);
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // 可视化投掷范围
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxThrowDistance);
        
        if (canGenerateWaves)
        {
            // 可视化音浪生成范围
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 2f);
        }
    }
}