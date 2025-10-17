using UnityEngine;
using TMPro;
using System.Collections;

public class Block : MonoBehaviour
{
    public int hp;
    public TextMeshPro text;
    private Column parentColumn;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Vector3 originalLocalPos;
    private bool isBobbing = false;

    public Column ParentColumn => parentColumn;


    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(int value, Column col)
    {
        hp = value;
        parentColumn = col;

        if (text != null) text.gameObject.SetActive(false);
    }
public void TriggerBobbing()
{
    if (!isBobbing)
        StartCoroutine(DamageEffect());
}

public void TakeDamage(int dmg)
{
    hp -= dmg;
    if (!isBobbing)
        StartCoroutine(DamageEffect());
 
    
    if (hp <= 0)
    {
        parentColumn.OnBlockDestroyed(this);
        Destroy(gameObject);
    }
}

    private IEnumerator DamageEffect()
    {
        isBobbing = true;
        originalLocalPos = transform.localPosition;
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            spriteRenderer.color = Color.white;
        }
        float duration = 0.1f;
        float elapsed = 0f;
        float bobbingAmount = 0.15f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime; 
            float progress = elapsed / duration;
            float yOffset = Mathf.Sin(progress * Mathf.PI * 2f) * bobbingAmount;
            transform.localPosition = originalLocalPos + new Vector3(0, yOffset, 0);
            
            yield return null;
        }
        transform.localPosition = originalLocalPos;
        
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
        
        isBobbing = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player'a hasar veriliyor!");
            GameManager.Instance.TakeDamage();
        }
    }
}