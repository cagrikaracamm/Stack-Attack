using UnityEngine;
using System.Collections.Generic;

public enum CollectableType { PlayerTouch, BulletHit }

[System.Serializable]
public class StageItemData
{
    public string name;
    public Sprite sprite;
    public Vector2 size;
    public CollectableType type;
    public float duration; 
}

public class StageItemDatabase : MonoBehaviour
{
    [Header("Prefab Settings")]
    public GameObject stageItemPrefab; 

    private Dictionary<string, StageItemData> itemDict = new Dictionary<string, StageItemData>()
    {
        { "Gold", new StageItemData 
            { 
                name = "Gold", 
                sprite = null, 
                size = Vector2.one/8, 
                type = CollectableType.PlayerTouch, 
                duration = 0f 
            } 
        },
        { "Thorn", new StageItemData 
            { 
                name = "Thorn", 
                sprite = null, 
                size = Vector2.one/8, 
                type = CollectableType.PlayerTouch, 
                duration = 0f 
            } 
        },
        { "Health", new StageItemData 
            { 
                name = "Health", 
                sprite = null, 
                size = Vector2.one/5, 
                type = CollectableType.PlayerTouch, 
                duration = 0f 
            } 
        },
        { "Frenzy", new StageItemData 
            { 
                name = "Frenzy", 
                sprite = null, 
                size = Vector2.one/5, 
                type = CollectableType.PlayerTouch, 
                duration = 0f 
            } 
        },
        { "SuperCharge", new StageItemData 
            { 
                name = "SuperCharge", 
                sprite = null, 
                size = Vector2.one/5,
                type = CollectableType.PlayerTouch, 
                duration = 0f 
            } 
        },
        { "Dynamite", new StageItemData 
            { 
                name = "Dynamite", 
                sprite = null, 
                size = Vector2.one/5,
                type = CollectableType.BulletHit, 
                duration = 0f 
            } 
        },
    };

    void Awake()
    {
        LoadSprites();
    }

    void LoadSprites()
    {
        foreach (var kvp in itemDict)
        {
            string spritePath = $"Sprites/{kvp.Key.ToLower()}";
            Sprite sprite = Resources.Load<Sprite>(spritePath);
            
            if (sprite != null)
            {
                kvp.Value.sprite = sprite;
                Debug.Log($"✅ Sprite loaded: {kvp.Key}");
            }
            else
            {
                Debug.LogWarning($"⚠️ Sprite not found: {spritePath}");
            }
        }
    }

    public void SpawnItem(string itemName, Vector3 position)
    {
        if (!itemDict.ContainsKey(itemName))
        {
            Debug.LogError($"❌ Item not found in database: {itemName}");
            return;
        }

        if (stageItemPrefab == null)
        {
            Debug.LogError("❌ stageItemPrefab atanmadı! Inspector'dan ata!");
            return;
        }

        StageItemData data = itemDict[itemName];
        GameObject go = Instantiate(stageItemPrefab, position, Quaternion.identity);
        go.name = itemName; 
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr != null && data.sprite != null)
        {
            sr.sprite = data.sprite;
            go.transform.localScale = new Vector3(data.size.x, data.size.y, 1f);
        }
        else if (sr == null)
        {
            Debug.LogWarning($"⚠️ SpriteRenderer yok: {itemName}");
        }
        StageItemBase sib = go.GetComponent<StageItemBase>();
        if (sib != null)
        {
            sib.type = data.type;
            sib.duration = data.duration;
        }
        else
        {
            Debug.LogWarning($"⚠️ StageItemBase component yok! Ekleniyor...");
            sib = go.AddComponent<StageItemBase>();
            sib.type = data.type;
            sib.duration = data.duration;
        }
        if (go.GetComponent<Collider2D>() == null)
        {
            Debug.LogWarning($"⚠️ Collider2D yok! CircleCollider2D ekleniyor...");
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;
        }
        if (go.GetComponent<Rigidbody2D>() == null)
        { 
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f; 
            rb.bodyType = RigidbodyType2D.Kinematic;
        }


    }
    public bool HasItem(string itemName)
    {
        return itemDict.ContainsKey(itemName);
    }
    public StageItemData GetItemData(string itemName)
    {
        if (itemDict.ContainsKey(itemName))
            return itemDict[itemName];
        
        Debug.LogWarning($"⚠️ Item data bulunamadı: {itemName}");
        return null;
    }
}