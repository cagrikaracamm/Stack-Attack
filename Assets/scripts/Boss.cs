using UnityEngine;
using UnityEngine.UI;
using System.Collections;
 
public class Boss : MonoBehaviour
{
    [Header("Boss Stats")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("UI References")]
    public Image healthFill;          
    public Image healthBackground;    

    [Header("Effects")]
    public float bobbingAmount = 0.15f;
    public float damageFlashTime = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isBobbing = false;
    public static bool can_damage = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    void Update()
    {

    }

    public void TakeDamage(float damage)

    {
        if (can_damage == false) return;
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        StartCoroutine(DamageFlash());
        if (!isBobbing)
            StartCoroutine(BobbingEffect());

        UpdateHealthUI();

        if (currentHealth <= 0)
            Die();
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
        float duration = 0.15f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            float yOffset = Mathf.Sin(progress * Mathf.PI * 2f) * bobbingAmount;
            transform.localPosition = originalPos + new Vector3(0, yOffset, 0);
            yield return null;
        }

        transform.localPosition = originalPos;
        isBobbing = false;
    }

    private void UpdateHealthUI()
    {
        if (healthFill != null)
            healthFill.fillAmount = currentHealth / maxHealth;
    }

    private void Die()
    {
        Debug.Log("Boss öldü!");
            if (GameManager.Instance != null)
        GameManager.Instance.OnBossDied();
        Destroy(gameObject);
    }


}
