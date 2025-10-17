using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;

public class StageItemBase : MonoBehaviour
{
    public CollectableType type;
    public float duration;
    public GameObject explosionEffectPrefab;
    public StageItemData stagedata;

    void Update()
    {
        transform.position += Vector3.down * 0.5f * Time.deltaTime;
        if (stagedata.name == "Gold")

        {
            Debug.Log("goldlar hızlandı");
            transform.position += Vector3.down * 1f * Time.deltaTime;
            
        }
    
                   if (transform.position.y < -5f)
    {
        Destroy(gameObject);
    }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (type == CollectableType.PlayerTouch && other.CompareTag("Player"))
        {
            Activate(other.gameObject);
            Destroy(gameObject);
        }
            if (type == CollectableType.BulletHit)
    {
        
        int bulletLayer = LayerMask.NameToLayer("Bullet");

        if (other.gameObject.layer == bulletLayer)
        {
            Activate(other.gameObject);
            Destroy(other.gameObject); 
            Destroy(gameObject); 
        }
    }
    }




    public void Activate(GameObject activator)
    {
        string itemName = gameObject.name.Replace("(Clone)", "").Trim();
        ApplyEffect(itemName, activator);
    }

    private void ApplyEffect(string itemName, GameObject activator)
    {
        switch (itemName)
        {
            case "Gold":
                GameManager.Instance.AddGold(1);

                break;

            case "Health":
                GameManager.Instance.playerHealth++;
                GameManager.Instance.uiManager.UpdateHealth(GameManager.Instance.playerHealth);
                Debug.Log("❤️ Health gained!");
                break;

            case "Thorn":
                GameManager.Instance.TakeDamage();
                Debug.Log("🌵 Thorn damage!");
                break;

            case "Frenzy":
                PlayerController player = FindAnyObjectByType<PlayerController>();
                if (player != null && player.weaponController != null)
                {
                    
                    player.StartCoroutine(FrenzyRoutine(player.weaponController, 5f));
                    
                    
                    GetComponent<SpriteRenderer>().enabled = false;
                    GetComponent<Collider2D>().enabled = false;
                    
                    
                    Destroy(gameObject, 5.2f);
                }
                else
                {
                    Debug.LogWarning("⚠️ Frenzy failed: Player or WeaponController not found!");
                    Destroy(gameObject);
                }
                break;

            case "SuperCharge":
                PlayerController.superChargeReady = true;
                Debug.Log("⚡ SuperCharge activated!");
                break;

            case "Dynamite":
                ExplodeDynamite();
                break;

            default:
                Debug.LogWarning($"⚠️ No effect defined for: {itemName}");
                break;
        }
    }

    
    private IEnumerator FrenzyRoutine(WeaponController weaponController, float duration)
    {
        Debug.Log("🔥 Frenzy started!");

        
        Dictionary<WeaponData, float> originalFireRates = new Dictionary<WeaponData, float>();
        
        foreach (var weapon in weaponController.activeWeapons)
        {
            originalFireRates[weapon] = weapon.config.fireRate;
            weapon.config.fireRate *= 0.5f;
            
            Debug.Log($"🔥 {weapon.config.bulletName} fire rate: {originalFireRates[weapon]:F2} → {weapon.config.fireRate:F2}");
        }

        
        yield return new WaitForSeconds(duration);

        
        foreach (var weapon in weaponController.activeWeapons)
        {
            if (originalFireRates.ContainsKey(weapon))
            {
                weapon.config.fireRate = originalFireRates[weapon];
                Debug.Log($"🔥 {weapon.config.bulletName} fire rate restored: {weapon.config.fireRate:F2}");
            }
        }

        Debug.Log("🔥 Frenzy ended!");
    }

private void ExplodeDynamite()
{
    Debug.Log("💣 Dynamite exploding!");

    
    if (explosionEffectPrefab != null)
    {
        GameObject explosion = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
        Destroy(explosion, 1f);
    }

    
    int targetLayers = LayerMask.GetMask("Block", "Boss");
    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 3f, targetLayers); 

    Debug.Log($"💥 Patlama {hits.Length} hedefe temas etti.");

    foreach (Collider2D hit in hits)
    {
        if (hit.gameObject.layer == LayerMask.NameToLayer("Block"))
        {
            Block block = hit.GetComponent<Block>();
            if (block != null)
            {
                block.ParentColumn.DealDamage(50);
                Debug.Log($"🎯 Block hasar aldı: {block.name}");
            }
        }
        else if (hit.gameObject.layer == LayerMask.NameToLayer("Boss"))
        {
            Boss boss = hit.GetComponent<Boss>();
            if (boss != null)
            {
                boss.TakeDamage(50);
                Debug.Log($"🔥 Boss patlamadan hasar aldı: {boss.name}");
            }
        }
    }

    Destroy(gameObject); 
}


}