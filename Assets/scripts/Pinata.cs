using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Pinata : MonoBehaviour
{
    [Header("Pinata Stats")]
    public float maxHealth = 100f;
    public float lifetime = 10f; 
    private float currentHealth;
    private float remainingTime;

    [Header("UI References")]
    public Image timerFill;           
    public Image timerBackground;     

    [Header("Gold Drops")]
    public int goldPerHit = 1;           
    public int goldOnDestroy = 20;       
    public float goldSpawnRadius = 1f;   

    [Header("Effects")]
    public float bobbingAmount = 0.2f;
    public float bobbingDuration = 0.1f; 
    public float damageFlashTime = 0.08f; 

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isBobbing = false;
    private bool isDestroyed = false;
    private bool timerStarted = false;
    public static bool can_damage = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;

        currentHealth = maxHealth;
        remainingTime = lifetime;

        UpdateTimerUI();

        

    }

    void Update()
    {
        
        if (!isDestroyed)
        {
            remainingTime -= Time.deltaTime;
            UpdateTimerUI();
        }
    }

public void StartLifetimeTimer()
{
    if (timerStarted || isDestroyed) return;
    timerStarted = true;
    StartCoroutine(LifetimeCountdown());
}
    public void TakeDamage(float damage)
    {
        if (isDestroyed) return;
        if (can_damage == false) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        
        if (spriteRenderer != null)
            StartCoroutine(DamageFlash());
        
        
        if (!isBobbing)
            StartCoroutine(BobbingEffect());

        
        SpawnGoldAround(goldPerHit);

        
        if (currentHealth <= 0)
            DestroyPinata(true); 
    }

    private IEnumerator LifetimeCountdown()
    {
        yield return new WaitForSeconds(lifetime);

        
        if (!isDestroyed)
            DestroyPinata(false); 
    }

    private void DestroyPinata(bool wasDestroyed)
    {
        if (isDestroyed) return;
        isDestroyed = true;

        if (wasDestroyed)
        {
            
            Debug.Log("🎉 Pinata yok edildi! Bol gold!");
            SpawnGoldAround(goldOnDestroy);
        }
        else
        {
            
            Debug.Log("😢 Pinata kaçtı!");
            SpawnGoldAround(goldPerHit * 2); 
        }

        Destroy(gameObject);
    }

    private void SpawnGoldAround(int amount)
    {
        
        StageItemDatabase itemDatabase = FindAnyObjectByType<StageItemDatabase>();
        
        if (itemDatabase == null)
        {
            Debug.LogWarning("⚠️ StageItemDatabase sahnede bulunamadı!");
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            
            Vector2 randomOffset = Random.insideUnitCircle * goldSpawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0);

            itemDatabase.SpawnItem("Gold", spawnPos);
        }
    }

    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(damageFlashTime);
        spriteRenderer.color = originalColor;
    }

    private IEnumerator BobbingEffect()
    {
        isBobbing = true;
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < bobbingDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / bobbingDuration;
            float yOffset = Mathf.Sin(progress * Mathf.PI * 2f) * bobbingAmount;
            transform.localPosition = originalPos + new Vector3(0, yOffset, 0);
            yield return null;
        }

        transform.localPosition = originalPos;
        isBobbing = false;
    }

    private void UpdateTimerUI()
    {
        
        if (timerFill != null)
            timerFill.fillAmount = remainingTime / lifetime;
    }

    
    void OnTriggerEnter2D(Collider2D col)
    {
        
        if (col.gameObject.layer == LayerMask.NameToLayer("Bullet"))
        {
            BulletBase bullet = col.GetComponent<BulletBase>();
            if (bullet != null && bullet.config != null)
            {
                TakeDamage(bullet.config.damage);

                
                if (bullet.config.piercingCount > 0)
                {
                    
                    return;
                }

                
                if (bullet.config.canExplode)
                {
                     
                }

                Destroy(col.gameObject); 
            }
        }
    }
}