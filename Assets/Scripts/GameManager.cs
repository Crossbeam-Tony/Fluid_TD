using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public int startingHealth = 20;
    public int startingCurrency = 100;
    public int towerCost = 25;
    
    [Header("UI References")]
    public Text healthText;
    public Text currencyText;
    public Text waveText;
    public GameObject gameOverPanel;
    public GameObject victoryPanel;
    
    [Header("Enemy Spawning")]
    // Note: Enemy spawning is now handled by WaveManager
    // These fields are kept for compatibility but not used
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public Transform[] waypoints;
    public float spawnInterval = 2f;
    public int enemiesPerWave = 10;
    
    private int currentHealth;
    private int currentCurrency;
    private int currentWave = 1;
    private int enemiesSpawned = 0;
    private int enemiesDefeated = 0;
    private bool isGameOver = false;
    private bool isWaveActive = false;
    
    // Events
    public System.Action<int> OnHealthChanged;
    public System.Action<int> OnCurrencyChanged;
    public System.Action<int> OnWaveChanged;
    public System.Action OnGameOver;
    public System.Action OnVictory;
    
    void Start()
    {
        InitializeGame();
    }
    
    public void InitializeGame()
    {
        currentHealth = startingHealth;
        currentCurrency = startingCurrency;
        currentWave = 1;
        enemiesSpawned = 0;
        enemiesDefeated = 0;
        isGameOver = false;
        isWaveActive = false;
        
        UpdateUI();
        
        // Hide game over/victory panels
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
        
        //Debug.Log("Game initialized!");
    }
    
    void Update()
    {
        // Note: Wave management is now handled by WaveManager
        // This Update method is kept for other game logic
    }
    
    public void TakeDamage(int damage)
    {
        if (isGameOver)
            return;
        
        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth);
        UpdateUI();
        
        //Debug.Log($"Player took {damage} damage! Health: {currentHealth}");
        
        if (currentHealth <= 0)
        {
            GameOver();
        }
    }
    
    public bool CanAffordTower()
    {
        return currentCurrency >= towerCost;
    }
    
    public bool PurchaseTower()
    {
        if (CanAffordTower())
        {
            currentCurrency -= towerCost;
            OnCurrencyChanged?.Invoke(currentCurrency);
            UpdateUI();
            
            //Debug.Log($"Tower purchased! Currency: {currentCurrency}");
            return true;
        }
        
        //Debug.Log("Not enough currency to purchase tower!");
        return false;
    }
    
    public void AddCurrency(int amount)
    {
        currentCurrency += amount;
        OnCurrencyChanged?.Invoke(currentCurrency);
        UpdateUI();
        
        //Debug.Log($"Added {amount} currency! Total: {currentCurrency}");
    }
    
    public void EnemyDefeated()
    {
        // Note: Enemy defeat tracking is now handled by WaveManager
        // This method is kept for compatibility but not used
        
        // Add currency for defeating enemy
        AddCurrency(10);
        
        //Debug.Log("Enemy defeated! (WaveManager handles defeat tracking)");
    }
    
    void GameOver()
    {
        isGameOver = true;
        OnGameOver?.Invoke();
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        
        //Debug.Log("Game Over!");
    }
    
    void Victory()
    {
        isGameOver = true;
        OnVictory?.Invoke();
        
        if (victoryPanel != null)
            victoryPanel.SetActive(true);
        
        //Debug.Log("Victory!");
    }
    
    void UpdateUI()
    {
        if (healthText != null)
            healthText.text = $"Health: {currentHealth}";
        
        if (currencyText != null)
            currencyText.text = $"Currency: {currentCurrency}";
        
        if (waveText != null)
            waveText.text = $"Wave: {currentWave}";
    }
    
    // Public getters
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public int GetCurrentCurrency()
    {
        return currentCurrency;
    }
    
    public int GetCurrentWave()
    {
        return currentWave;
    }
    
    public int GetTowerCost()
    {
        return towerCost;
    }
    
    public bool IsGameOver()
    {
        return isGameOver;
    }
    
    public bool IsWaveActive()
    {
        return isWaveActive;
    }
    
    // UI Button methods
    public void OnStartWaveButtonClicked()
    {
        // Note: Wave starting is now handled by WaveManager
        // This method is kept for UI compatibility but not used
        //Debug.Log("Wave starting is now handled by WaveManager");
    }
    
    public void OnRestartButtonClicked()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    
    public void OnMainMenuButtonClicked()
    {
        // Load main menu scene
        //Debug.Log("Returning to main menu...");
    }
} 