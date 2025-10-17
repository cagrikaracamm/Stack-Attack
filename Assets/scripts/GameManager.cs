using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public LevelManager levelManager;
    public UIManager uiManager;
    public UpgradeSystem upgradeSystem;
    public WeaponController weaponController;
    public PlayerShield shield; 

    [Header("Player Stats")]
    [SerializeField] private int startLevel = 1; 
    public int currentLevel = 1;
    public int stageXP = 0;
    public int stageXPToNextCard = 100;
    public float xpGrowthRate = 1.8f;
    public int goldAmount = 0;
    public int playerHealth = 3;

    [HideInInspector] public int totalBlocks;
    [HideInInspector] public int destroyedBlocks;

    public float invincibleTime = 2f;
    private bool isInvincible = false;
    private int damageIncrease = 2;
    public BulletConfig uziWeapon;
    public BulletConfig kunaiWeapon;
    public GameObject gameOverPanel;


    void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
                if (!upgradeSystem.usableWeapons.Any(w => w.bulletName == "Uzi") && uziWeapon != null && currentLevel > 1)
{
    upgradeSystem.usableWeapons.Add(uziWeapon);
}

if (!upgradeSystem.usableWeapons.Any(w => w.bulletName == "Kunai") && kunaiWeapon != null && currentLevel > 2)
{
    upgradeSystem.usableWeapons.Add(kunaiWeapon);
}
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", startLevel);
        StartStage(currentLevel);

    }
   
    public void RestartGame()
    {
        Debug.Log("🔄 Sahne yeniden yükleniyor... (Kaydedilen level: " + currentLevel + ")");
        
    
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.Save();
        if (Instance == this)
            Instance = null;
        
        Destroy(gameObject);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartStage(int level)

    {
                if (!upgradeSystem.usableWeapons.Any(w => w.bulletName == "Uzi") && uziWeapon != null && currentLevel > 1)
{
    upgradeSystem.usableWeapons.Add(uziWeapon);
}

if (!upgradeSystem.usableWeapons.Any(w => w.bulletName == "Kunai") && kunaiWeapon != null && currentLevel > 2)
{
    upgradeSystem.usableWeapons.Add(kunaiWeapon);
}
        destroyedBlocks = 0;
        totalBlocks = 0;
        stageXP = 0;

        if (uiManager != null)
        {
            uiManager.InitializeStage(level);
            uiManager.UpdateHealth(playerHealth);
            uiManager.UpdateGold(goldAmount);
            uiManager.UpdateXP(stageXP, stageXPToNextCard);
        }
        
        if (levelManager != null)
            levelManager.StartDynamicLevel(level);
    }

    public void NotifyBlockSpawned()
    {
        totalBlocks++;
    }

    public void NotifyColumnDestroyed(int xpAmount = 10)
    {
        stageXP += xpAmount;

        while (stageXP >= stageXPToNextCard)
        {
            stageXP -= stageXPToNextCard;
            if (upgradeSystem != null)
                upgradeSystem.ShowUpgradeCards();

            stageXPToNextCard = Mathf.RoundToInt(stageXPToNextCard * xpGrowthRate);
        }

        if (uiManager != null)
            uiManager.UpdateXP(stageXP, stageXPToNextCard);
    }

    public void OnBossDied()
    {
        Debug.Log("✅ Boss öldü!");

        BulletConfig weaponToAdd = null;
        damageIncrease = currentLevel * 3;

        if (currentLevel == 1)
            weaponToAdd = uziWeapon;
        else if (currentLevel == 4 )
            weaponToAdd = kunaiWeapon;

        if (uiManager != null)
        {
            if (weaponToAdd != null)
                uiManager.ShowLevelCompleteScreen(weaponToAdd, $"All Weapon Damage +{damageIncrease}");
            else
                uiManager.ShowLevelCompleteScreen(null, $"All Weapon Damage +{damageIncrease}");
        }
     
        MultiplyAllWeaponDamage(damageIncrease);
        currentLevel++;
        PlayerPrefs.SetInt("CurrentLevel", currentLevel);
        PlayerPrefs.Save();
        

    }

    public void StartStage() 
    {
        StartCoroutine(NextStageDelay());

    }

    public void StartNextStage()
    {
        if (uiManager != null)
        {
            if (uiManager.levelCompletePanel != null)
                uiManager.levelCompletePanel.SetActive(false);
            if (uiManager.mainMenuPanel != null)
                uiManager.mainMenuPanel.SetActive(false);
            if (uiManager.pausePanel != null)
                uiManager.pausePanel.SetActive(false);
        }

        weaponController.LoadWeaponDefaults();
        Time.timeScale = 1;
        StartStage(currentLevel);
    }

    IEnumerator NextStageDelay()
    {
        yield return new WaitForSeconds(3f);
        StartStage(currentLevel);
    }

    public void NotifyBlockDestroyed()
    {
        destroyedBlocks++;
    }

    public void AddGold(int amount)
    {
        goldAmount += amount;
        if (uiManager != null)
            uiManager.UpdateGold(goldAmount);
    }

    public void TakeDamage()
    {
        if (isInvincible) return;

        playerHealth--;
        
        if (uiManager != null)
            uiManager.UpdateHealth(playerHealth);
        
        StartCoroutine(TemporaryInvincible());

        if (playerHealth <= 0)
        {
            Debug.Log("💀 GAME OVER");
            GameOver();
        }
    }

    void GameOver()
    {
        if (gameOverPanel != null)
        {
           gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void MultiplyAllWeaponDamage(int multiplier)
    {
        if (weaponController == null) return;

        foreach (var wd in weaponController.allWeapons)
        {
            if (wd.config != null)
            {
                wd.config.damage = Mathf.RoundToInt(wd.config.damage + multiplier);
            }
        }
        
        Debug.Log($"✅ Tüm silahların damage'i {multiplier} ile çarpıldı.");
    }

    private IEnumerator TemporaryInvincible()
    {
        isInvincible = true;

        if (shield != null)
        {
            shield.gameObject.SetActive(true);
            shield.ActivateShield();
        }

        yield return new WaitForSeconds(invincibleTime);

        if (shield != null)
        {
            shield.DeactivateShield();
            shield.gameObject.SetActive(false);
        }

        isInvincible = false;
    }
    
}