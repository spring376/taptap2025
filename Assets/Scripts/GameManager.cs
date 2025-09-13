using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("游戏设置")]
    public bool pauseOnStart = false;
    public KeyCode pauseKey = KeyCode.Escape;
    public KeyCode restartKey = KeyCode.R;
    
    [Header("玩家引用")]
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    
    [Header("铃铛管理")]
    public GameObject bellPrefab;
    public int maxBells = 3;  // 同时存在的最大铃铛数量
    public KeyCode throwBellKey = KeyCode.Mouse0;  // 左键投掷
    public KeyCode recallBellKey = KeyCode.Mouse1; // 右键回收
    
    [Header("UI引用")]
    public GameObject pauseMenu;
    public GameObject gameOverScreen;
    
    // 游戏状态
    private bool isPaused = false;
    private bool isGameOver = false;
    private GameObject currentPlayer;
    private Camera mainCamera;
    
    // 铃铛管理
    private Bell[] activeBells;
    private int currentBellIndex = 0;
    
    // 单例模式
    public static GameManager Instance { get; private set; }
    
    void Awake()
    {
        // 单例模式设置
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // 初始化
        mainCamera = Camera.main;
        activeBells = new Bell[maxBells];
    }
    
    void Start()
    {
        InitializeGame();
        
        if (pauseOnStart)
        {
            PauseGame();
        }
    }
    
    void Update()
    {
        HandleInput();
    }
    
    void HandleInput()
    {
        // 暂停游戏
        if (Input.GetKeyDown(pauseKey))
        {
            TogglePause();
        }
        
        // 重启游戏
        if (Input.GetKeyDown(restartKey))
        {
            RestartGame();
        }
        
        // 铃铛操作（只在游戏运行时）
        if (!isPaused && !isGameOver)
        {
            HandleBellInput();
        }
    }
    
    void HandleBellInput()
    {
        // 投掷铃铛
        if (Input.GetKeyDown(throwBellKey))
        {
            ThrowBell();
        }
        
        // 回收铃铛
        if (Input.GetKeyDown(recallBellKey))
        {
            RecallNearestBell();
        }
    }
    
    void InitializeGame()
    {
        isPaused = false;
        isGameOver = false;
        
        // 创建玩家
        SpawnPlayer();
        
        // 初始化UI
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (gameOverScreen != null) gameOverScreen.SetActive(false);
        
        Debug.Log("游戏初始化完成");
    }
    
    void SpawnPlayer()
    {
        if (playerPrefab == null) return;
        
        Vector3 spawnPosition = playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;
        currentPlayer = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
        
        Debug.Log("玩家已生成");
    }
    
    void ThrowBell()
    {
        if (bellPrefab == null || currentPlayer == null) return;
        
        // 找到空闲的铃铛槽位
        int emptySlot = -1;
        for (int i = 0; i < maxBells; i++)
        {
            if (activeBells[i] == null)
            {
                emptySlot = i;
                break;
            }
        }
        
        if (emptySlot == -1)
        {
            Debug.Log("已达到最大铃铛数量，无法投掷更多铃铛");
            return;
        }
        
        // 计算投掷方向（从玩家到鼠标位置）
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        
        Vector2 throwDirection = (mouseWorldPos - currentPlayer.transform.position).normalized;
        
        // 在玩家位置生成铃铛
        GameObject bellObject = Instantiate(bellPrefab, currentPlayer.transform.position, Quaternion.identity);
        Bell bell = bellObject.GetComponent<Bell>();
        
        if (bell != null)
        {
            // 投掷铃铛
            bell.ThrowBell(throwDirection, bell.throwForce);
            activeBells[emptySlot] = bell;
            
            Debug.Log($"投掷铃铛到槽位 {emptySlot}");
        }
    }
    
    void RecallNearestBell()
    {
        Bell nearestBell = null;
        float nearestDistance = float.MaxValue;
        int nearestIndex = -1;
        
        // 找到离玩家最近的固定铃铛
        for (int i = 0; i < maxBells; i++)
        {
            if (activeBells[i] != null && activeBells[i].isFixed)
            {
                float distance = Vector2.Distance(currentPlayer.transform.position, activeBells[i].transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestBell = activeBells[i];
                    nearestIndex = i;
                }
            }
        }
        
        if (nearestBell != null)
        {
            nearestBell.RecallBell();
            activeBells[nearestIndex] = null;
            Debug.Log($"回收了槽位 {nearestIndex} 的铃铛");
        }
        else
        {
            Debug.Log("没有可回收的铃铛");
        }
    }
    
    public void TogglePause()
    {
        if (isGameOver) return;
        
        isPaused = !isPaused;
        
        if (isPaused)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }
    
    void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;
        
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(true);
        }
        
        Debug.Log("游戏已暂停");
    }
    
    void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }
        
        Debug.Log("游戏已恢复");
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        
        // 清理所有铃铛
        ClearAllBells();
        
        // 重新加载当前场景
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
        Debug.Log("游戏重启");
    }
    
    public void GameOver()
    {
        if (isGameOver) return;
        
        isGameOver = true;
        Time.timeScale = 0f;
        
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }
        
        Debug.Log("游戏结束");
    }
    
    void ClearAllBells()
    {
        for (int i = 0; i < maxBells; i++)
        {
            if (activeBells[i] != null)
            {
                Destroy(activeBells[i].gameObject);
                activeBells[i] = null;
            }
        }
    }
    
    // 外部调用的方法
    public bool IsPaused()
    {
        return isPaused;
    }
    
    public bool IsGameOver()
    {
        return isGameOver;
    }
    
    public GameObject GetPlayer()
    {
        return currentPlayer;
    }
    
    public int GetActiveBellCount()
    {
        int count = 0;
        for (int i = 0; i < maxBells; i++)
        {
            if (activeBells[i] != null)
            {
                count++;
            }
        }
        return count;
    }
    
    public Bell[] GetActiveBells()
    {
        return activeBells;
    }
    
    // 场景切换时调用
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        // 应用失去焦点时自动暂停
        if (pauseStatus && !isPaused && !isGameOver)
        {
            PauseGame();
        }
    }
    
    void OnDestroy()
    {
        // 确保时间倍率重置
        Time.timeScale = 1f;
    }
    
    // 调试信息显示
    void OnGUI()
    {
        if (!Debug.isDebugBuild) return;
        
        GUI.Label(new Rect(10, 50, 200, 20), $"铃铛数量: {GetActiveBellCount()}/{maxBells}");
        GUI.Label(new Rect(10, 70, 200, 20), $"游戏状态: {(isPaused ? "暂停" : isGameOver ? "结束" : "运行中")}");
        
        // 控制提示
        GUI.Label(new Rect(10, 120, 300, 20), "左键: 投掷铃铛");
        GUI.Label(new Rect(10, 140, 300, 20), "右键: 回收铃铛");
        GUI.Label(new Rect(10, 160, 300, 20), "Shift: 摇铃");
        GUI.Label(new Rect(10, 180, 300, 20), "ESC: 暂停");
        GUI.Label(new Rect(10, 200, 300, 20), "R: 重启");
    }
}