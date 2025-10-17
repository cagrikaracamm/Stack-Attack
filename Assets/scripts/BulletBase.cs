using UnityEngine;

public enum BulletMovementType
{
    Straight,
    curved,
    returning
}

public class BulletBase : MonoBehaviour
{
    [HideInInspector]
    public BulletConfig config;

    private Rigidbody2D rb;
    private float timer;
    private Vector2 startPos;
    private Vector2 targetPos;
    private int remainingPiercing;
    private Vector2 initialDirection;
    private float horizontalDirection;
    private Transform spriteChild; 
    public GameObject explosionEffectPrefab;
private bool hasReturned = false;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        timer = 0f;

        if (config != null)
        {
            remainingPiercing = config.piercingCount;
            initialDirection = transform.up;
            startPos = transform.position;
            
            
            if (config.movementType == BulletMovementType.returning)
            {
                spriteChild = transform.Find("sprite");
            }
        }
    }

    void Update()
    {
        if (config == null) return;
        timer += Time.deltaTime;

        switch (config.movementType)
        {
            case BulletMovementType.Straight: MoveStraight(); break;
            case BulletMovementType.curved: Curved(); break;
            case BulletMovementType.returning: Returning(); break;
        }

        if (timer >= config.lifetime)
            Destroy(gameObject);
    }

    public void Initialize(BulletConfig newConfig, Vector2 shootDirection)
    {
        config = newConfig;
        rb = GetComponent<Rigidbody2D>();
        remainingPiercing = config.piercingCount;
        initialDirection = shootDirection;

        float spreadAngle = Random.Range(-config.spreadAngle, config.spreadAngle);
        shootDirection = Quaternion.Euler(0, 0, spreadAngle) * shootDirection;

        rb.linearVelocity = shootDirection * config.speed;
        transform.localScale = Vector3.one * config.size;
    }

    void MoveStraight()
    {
        rb.linearVelocity = initialDirection * config.speed * config.speedMultiplier;
    }

    
    
    
    void Curved()
    {
        if (targetPos == Vector2.zero)
        {
            startPos = transform.position;

            
            Vector2 screenCenter = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
            
            float targetX = screenCenter.x + Random.Range(-2f, 2f); 
            float targetY = startPos.y + Random.Range(2f, 6f); 
            
            targetPos = new Vector2(targetX, targetY);
        }

        float journeyTime = 1.8f;
        float t = Mathf.Clamp01(timer / journeyTime);

        
        float currentX = Mathf.Lerp(startPos.x, targetPos.x, t);

        
        float height = 3f;
        float parabola = height * Mathf.Sin(t * Mathf.PI);
        float currentY = Mathf.Lerp(startPos.y, targetPos.y, t) + parabola;

        rb.MovePosition(new Vector2(currentX, currentY));

        
        if (t >= 0.95f)
        {
            Explode();
            Destroy(gameObject);
        }
    }

    
    
    
void Returning()
    {
    
    if (targetPos == Vector2.zero)
    {
        startPos = transform.position;
        horizontalDirection = Random.value > 0.5f ? 1f : -1f; 
        targetPos = startPos + Vector2.up * 6f; 
    }

    float speed = config.speed * config.speedMultiplier;
    float t = timer / config.lifetime;

    
    bool returningPhase = hasReturned;

    
    float phaseT = returningPhase ? (1f - t) * 2f : t * 2f;
    phaseT = Mathf.Clamp01(phaseT);

    
    float yPos = Mathf.Lerp(startPos.y, targetPos.y, phaseT);

    
    float curveAmount = 2f; 
    float xOffset = Mathf.Sin(phaseT * Mathf.PI) * curveAmount * (returningPhase ? -horizontalDirection : horizontalDirection);

    Vector2 newPos = new Vector2(startPos.x + xOffset, yPos);
    rb.MovePosition(newPos);

    
    if (spriteChild != null)
        spriteChild.Rotate(0, 0, 360f * Time.deltaTime * horizontalDirection);

    
    if (!hasReturned && t >= 0.5f)
        hasReturned = true;

    
    if (hasReturned && phaseT <= 0.05f)
        Destroy(gameObject);
}


    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.layer == LayerMask.NameToLayer("Block"))
        {
            Block block = col.GetComponent<Block>();
            if (block != null)
            {
                block.ParentColumn.DealDamage(config.damage);

                if (config.canExplode)
                    Explode();
            }

            if (remainingPiercing > 0)
            {
                remainingPiercing--;
                return;
            }

            Destroy(gameObject);
        }
    else if (col.gameObject.layer == LayerMask.NameToLayer("Boss"))
    {
        Boss boss = col.GetComponent<Boss>();
        if (boss != null)
        { 
            boss.TakeDamage(config.damage); 

            if (config.canExplode)
                Explode();
        }

        if (remainingPiercing > 0)
        {
            remainingPiercing--;
            return;
        }

        Destroy(gameObject);
    }
        
    }

void Explode()
{
    if (explosionEffectPrefab != null)
    {
        GameObject explosion = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        Destroy(explosion, 1f);
    }


    int targetLayers = LayerMask.GetMask("Block", "Boss");
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, config.explosionRadius, targetLayers);

    Debug.Log($"💥 Patlama {hits.Length} hedefe temas etti.");

    foreach (Collider2D hit in hits)
    {
        if (hit.gameObject.layer == LayerMask.NameToLayer("Block"))
        {
            Block block = hit.GetComponent<Block>();
            if (block != null)
            {
                block.ParentColumn.DealDamage(config.explosionDamage);
            }
        }
        else if (hit.gameObject.layer == LayerMask.NameToLayer("Boss"))
        {
            Boss boss = hit.GetComponent<Boss>();
            if (boss != null)
            {
                boss.TakeDamage(config.explosionDamage);
                Debug.Log($"🔥 Boss patlamadan hasar aldı: {boss.name}");
            }
        }
    }
}



    

    void OnDrawGizmosSelected()
    {
        if (config != null && config.canExplode)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, config.explosionRadius);
        }
    }
}