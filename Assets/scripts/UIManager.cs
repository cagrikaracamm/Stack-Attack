using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    [Header("Progress Bar")]
    public Slider progressBar;
    public TextMeshProUGUI phaseText;

    [Header("XP")]
    public Slider xpBar;

    [Header("Health")]
    public Transform healthContainer;
    public string healthSpritePath = "Sprites/health";
    private Sprite heartSprite;

    [Header("Gold")]
    public TextMeshProUGUI goldText;

    private int currentHearts = 0;
    private int totalBlockWaves = 3;
    private int currentBlockWave = 0;
    private float progressPerWave = 0f;
    private Coroutine smoothFillRoutine;
        [Header("Level Complete UI")]
    public GameObject levelCompletePanel;

    public Image weaponIconImage;     
    public TMP_Text weaponNameText;
    public TMP_Text allWeaponText;
    public GameObject mainMenuPanel;
    public GameObject pausePanel;

    public AudioSource audioSource;       
public AudioClip mainMenuMusicClip;   
    public AudioClip gameMusicClip;
    public TMP_Text levelText;
 
    [Range(0f, 1f)] public float musicVolume = 0.1f;
    public float menuVolume = 0.5f;
public float gameVolume = 0.2f; 

    void Update()
    {
        HandleAudio();
        levelText.text = "LEVEL " + GameManager.Instance.currentLevel.ToString();
     if (mainMenuPanel != null && mainMenuPanel.activeSelf)
        Time.timeScale = 0;
    }
  
    public void InitializeStage(int stage)
    {
        totalBlockWaves = 3;
        currentBlockWave = 0;
        progressPerWave = 1f / totalBlockWaves;

        if (progressBar != null)
        {
            progressBar.maxValue = 1f;
            progressBar.value = 0f;
        }

        HidePhaseText();
        LoadHeartSprite();
    }

public void ShowLevelCompleteScreen(BulletConfig unlockedWeapon = null, string allDamageText = "")
{

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);
        Time.timeScale = 0;


    if (unlockedWeapon != null && unlockedWeapon.bulletIcon != null)
    {
        if (weaponIconImage != null)
        {
            weaponIconImage.sprite = unlockedWeapon.bulletIcon;
            weaponIconImage.gameObject.SetActive(true);
        }

        if (weaponNameText != null)
        {
            weaponNameText.text = unlockedWeapon.bulletName;
            weaponNameText.gameObject.SetActive(true);
        }
    }
    else
    {
        if (weaponIconImage != null)
            weaponIconImage.gameObject.SetActive(false);

        if (weaponNameText != null)
            weaponNameText.gameObject.SetActive(false);
    }

    
    if (allWeaponText != null)
    {
        allWeaponText.text = allDamageText;
        allWeaponText.gameObject.SetActive(true);
    }
}

private void HandleAudio()
{
    bool anyPanelOpen = (mainMenuPanel != null && mainMenuPanel.activeSelf) ||
                        (pausePanel != null && pausePanel.activeSelf) ||
                        (levelCompletePanel != null && levelCompletePanel.activeSelf);

    if (anyPanelOpen)
    {
        
        if (audioSource.clip != mainMenuMusicClip)
        {
            audioSource.clip = mainMenuMusicClip;
            audioSource.volume = menuVolume;
            audioSource.loop = true;
            audioSource.Play();
        }
        else if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
    else
    {
        
        if (audioSource.clip != gameMusicClip)
        {
            audioSource.clip = gameMusicClip;
            audioSource.volume = gameVolume;
            audioSource.loop = true;
            audioSource.Play();
        }
        else if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}


    public void OnBlockWaveStart(int waveNumber)
    {
        currentBlockWave = waveNumber - 1; 
        HidePhaseText();
    }

  
public void UpdateBlockWaveProgress(float targetProgress)
{
    targetProgress = Mathf.Clamp01(targetProgress);

    if (progressBar != null)
    {
        if (smoothFillRoutine != null)
            StopCoroutine(smoothFillRoutine);
        smoothFillRoutine = StartCoroutine(SmoothFill(progressBar, targetProgress, 0.5f));
    }
}
    private IEnumerator SmoothFill(Slider bar, float target, float duration)
    {
        float start = bar.value;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            bar.value = Mathf.Lerp(start, target, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }

        bar.value = target;
    }

  
    public void OnBlockWaveComplete(int waveNumber)
    {
        currentBlockWave = waveNumber;
        float targetProgress = Mathf.Clamp01(currentBlockWave * progressPerWave);

        if (progressBar != null)
        {
            if (smoothFillRoutine != null)
                StopCoroutine(smoothFillRoutine);
            smoothFillRoutine = StartCoroutine(SmoothFill(progressBar, targetProgress, 0.6f));
        }

        Debug.Log($"✅ BlockWave {waveNumber} tamamlandı! Progress: {targetProgress * 100f:F1}%");
    }


    public void OnBreakPhase(int breakNumber)
    {
        ShowPhaseText("BREAK", Color.yellow, 2f);
    }


    public void OnBossPhase()
    {
        ShowPhaseText("BOSS", Color.red, 3f);
    }


    void ShowPhaseText(string text, Color color, float duration)
    {
        if (phaseText == null) return;

        phaseText.text = text;
        phaseText.color = color;
        phaseText.gameObject.SetActive(true);

        CancelInvoke(nameof(HidePhaseText));
        Invoke(nameof(HidePhaseText), duration);
    }

    void HidePhaseText()
    {
        if (phaseText != null)
            phaseText.gameObject.SetActive(false);
    }

    
    public void UpdateHealth(int health)
    {
        if (heartSprite == null)
            LoadHeartSprite();

        if (health != currentHearts)
        {
            currentHearts = Mathf.Max(0, health);
            RefreshHearts();
        }
    }

    private void LoadHeartSprite()
    {
        heartSprite = Resources.Load<Sprite>(healthSpritePath);
        if (heartSprite == null)
            Debug.LogError($"❌ Health sprite bulunamadı! Dosya yolu: Resources/{healthSpritePath}.png");
    }

    private void RefreshHearts()
    {
        foreach (Transform child in healthContainer)
            Destroy(child.gameObject);

        for (int i = 0; i < currentHearts; i++)
        {
            GameObject heart = new GameObject($"Heart_{i + 1}", typeof(Image));
            heart.transform.SetParent(healthContainer, false);

            Image img = heart.GetComponent<Image>();
            img.sprite = heartSprite;
            img.preserveAspect = true;
        }
    }

    public void UpdateXP(int currentXP, int maxXP)
    {
        if (xpBar != null)
        {
            xpBar.maxValue = maxXP;
            xpBar.value = currentXP;
        }
    }

    
    public void UpdateGold(int gold)
    {
        if (goldText != null)
        {
            goldText.text = gold.ToString();
        }
    }


public void OpenPauseMenu()
{
    if (pausePanel != null)
        pausePanel.SetActive(true);

    Time.timeScale = 0f; 
}

public void ClosePauseMenu()
{
    if (pausePanel != null)
        pausePanel.SetActive(false);

    Time.timeScale = 1f;
}




public void OpenMainMenu()
{
    if (mainMenuPanel != null)
        mainMenuPanel.SetActive(true);
    
    if (pausePanel != null)
        pausePanel.SetActive(false);

  
    Time.timeScale = 0f;


}

public void CloseMainMenu()
{
    if (mainMenuPanel != null)
        mainMenuPanel.SetActive(false);


    Time.timeScale = 1f;

  

}




}
