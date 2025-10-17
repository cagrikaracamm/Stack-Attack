using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Collections;

public class Column : MonoBehaviour
{
    public GameObject blockPrefab;
    public List<Block> blocks = new List<Block>();
     public float blockHeight = 0.9f;
    public float moveSpeed = 1f;
    [HideInInspector] public Vector3 rotationCenter;
    [HideInInspector] public float radius;
    [HideInInspector] public float angularSpeed;
    [HideInInspector] public float startAngle;
    private float currentAngle;
    
     
    private Vector3 originalPosition;
    private bool isBobbing = false;
        public AudioSource audioSource;     
public AudioClip damageSfx; 

     
    private static readonly float[] MainColors = new float[]
    {
        0f,       
        0.33f,    
        0.58f,    
        0.08f,    
        0.75f     
    };

    void Start()
    {
        currentAngle = startAngle;
        if (radius > 0f)
            transform.localPosition = new Vector3(Mathf.Cos(currentAngle * Mathf.Deg2Rad) * radius,
                                                  0,
                                                  0);
    }

    void Update()
    {
        if (transform.parent == null)
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;

        if (radius > 0f)
        {
            currentAngle += angularSpeed * Time.deltaTime;
            float rad = currentAngle * Mathf.Deg2Rad;

            Vector3 basePos = transform.parent != null ? transform.parent.position : rotationCenter;

            transform.position = new Vector3(
                basePos.x + Mathf.Cos(rad) * radius,
                basePos.y + Mathf.Sin(rad) * radius,
                0
            );
        }
            if (transform.position.y < -5f)
    {
            Destroy(gameObject);
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }
        
    }
    }

     
    public static float GetRandomMainColor()
    {
        return MainColors[Random.Range(0, MainColors.Length)];
    }

     
    public void SpawnStack(int blockCount, int totalHP, float hue)
    {
        blocks.Clear();

        float s = Random.Range(0.8f, 1f);  

        for (int i = 0; i < blockCount; i++)
        {
            GameObject go = Instantiate(blockPrefab, transform);
            float yOffset = i * blockHeight;
            float zOffset = -i * 0.01f;
            go.transform.localPosition = new Vector3(0, yOffset, zOffset);

            Block block = go.GetComponent<Block>();

            int blockHP = Mathf.CeilToInt((float)totalHP * (i + 1) / blockCount) - Mathf.CeilToInt((float)totalHP * i / blockCount);
            block.Init(blockHP, this);

            block.text.gameObject.SetActive(i == blockCount - 1);
            if (i == blockCount - 1)
                block.text.text = totalHP.ToString();

            Collider2D col = block.GetComponent<Collider2D>();
            if (col != null) col.enabled = (i == 0);

            blocks.Add(block);

             
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                float v = Mathf.Lerp(0.5f, 1f, (float)i / Mathf.Max(1, blockCount - 1));
                sr.color = Color.HSVToRGB(hue, s, v);
            }
        }
    }

     
    public void SpawnStack(int blockCount, int totalHP)
    {
        SpawnStack(blockCount, totalHP, GetRandomMainColor());
    }

public void DealDamage(int dmg)
{
    if (blocks.Count == 0) return;

    int remainingDamage = dmg;

    for (int i = blocks.Count - 1; i >= 0; i--)
    {
        Block b = blocks[i];

        if (remainingDamage <= 0) break;

        if (b.hp > remainingDamage)
        {
            b.TakeDamage(remainingDamage);
            remainingDamage = 0;
        }
        else
        {
            remainingDamage -= b.hp;
            b.TakeDamage(b.hp);
            OnBlockDestroyed(b);
        }
    }

     
    if (blocks.Count > 0)
    {
            blocks[blocks.Count - 1].TriggerBobbing();
           if (audioSource != null && damageSfx != null)
        audioSource.PlayOneShot(damageSfx);

         
        int totalHP = 0;
        foreach (var b in blocks) totalHP += b.hp;
        blocks[blocks.Count - 1].text.text = totalHP.ToString();
    }
}


    public void OnBlockDestroyed(Block block)
    {
        if (blocks.Contains(block)) blocks.Remove(block);

        for (int i = 0; i < blocks.Count; i++)
        {
            float zOffset = -i * 0.01f;
            blocks[i].transform.localPosition = new Vector3(0, i * blockHeight, zOffset);

            if (i == blocks.Count - 1)
            {
                blocks[i].text.gameObject.SetActive(true);

                int totalHP = 0;
                foreach (var b in blocks) totalHP += b.hp;
                blocks[i].text.text = totalHP.ToString();
            }
            else
                blocks[i].text.gameObject.SetActive(false);
        }

        if (blocks.Count == 0)
        {
            GameManager.Instance?.NotifyColumnDestroyed(10);
            Destroy(gameObject);
        }
    }

    public void SetRotation(Vector3 center, float radius, float angularSpeed, float startAngle = 0f, Transform parent = null)
    {
        this.rotationCenter = center;
        this.radius = radius;
        this.angularSpeed = angularSpeed;
        this.startAngle = startAngle;
        this.currentAngle = startAngle;

        if (parent != null)
            transform.parent = parent;

        Vector3 basePos = parent != null ? parent.position : center;
        transform.position = new Vector3(basePos.x + Mathf.Cos(currentAngle * Mathf.Deg2Rad) * radius,
                                         basePos.y,
                                         0);
    }

     
    public void TriggerBobbing()
    {
        if (!isBobbing)
            StartCoroutine(BobbingEffect());
    }

    private IEnumerator BobbingEffect()
    {
        isBobbing = true;
        originalPosition = transform.position;
        
        float duration = 0.1f;
        float elapsed = 0f;
        float bobbingAmount = 0.15f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / duration;
            
             
            float yOffset = Mathf.Sin(progress * Mathf.PI * 2f) * bobbingAmount;
            transform.position = originalPosition + new Vector3(0, yOffset, 0);
            
            yield return null;
        }
         
         
        transform.position = originalPosition;
        
        isBobbing = false;
    }
}