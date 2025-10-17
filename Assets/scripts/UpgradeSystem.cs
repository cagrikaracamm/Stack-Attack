using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public enum CardType { UnlockWeapon, UpgradeWeapon }
public enum BuffType { FireRate, BulletCount, Piercing, ExplosionSize, Size }

public class CardData
{
    public CardType type;
    public BulletConfig weaponConfig;
    public string title;
    public BuffType? buffType;
    public float buffValue; 
}

public class UpgradeSystem : MonoBehaviour
{
    [Header("References")]
    public WeaponController weaponController;
    public GameObject upgradePanel;
    public UpgradeCard[] cardSlots;

    [Header("Weapon Pools")]
    public List<BulletConfig> usableWeapons; 
    public List<BulletConfig> unlockedWeapons = new List<BulletConfig>();

    private Dictionary<string, BuffType[]> buffs = new Dictionary<string, BuffType[]>
    {
        { "Ball", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Piercing } },
        { "Rocket", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.ExplosionSize } },
        { "Boomerang", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Size } },
        { "Uzi", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Piercing } },
        { "Kunai", new BuffType[]{ BuffType.FireRate, BuffType.BulletCount, BuffType.Piercing } },

    };

    void Start()
    {
        upgradePanel.SetActive(false);
        foreach (var w in weaponController.activeWeapons)
            unlockedWeapons.Add(w.config);
    }

    public void ShowUpgradeCards()
    {
        Time.timeScale = 0f;
        upgradePanel.SetActive(true);

        List<CardData> cards = GenerateCards();

        for (int i = 0; i < cardSlots.Length; i++)
        {
            if (i < cards.Count)
            {
                cardSlots[i].gameObject.SetActive(true);
                cardSlots[i].Setup(cards[i], this);
            }
            else
            {
                cardSlots[i].gameObject.SetActive(false);
            }
        }
    }

private List<CardData> GenerateCards()
{
    List<CardData> cards = new List<CardData>();
    var active = weaponController.activeWeapons;
    HashSet<string> usedCombinations = new HashSet<string>(); 

    bool canUnlock = usableWeapons.Count > 0;
    float unlockChance = active.Count == 1 ? 0.8f : 0.15f;

    for (int i = 0; i < 3; i++)
    {
        float rand = Random.value;

        if (canUnlock && rand < unlockChance)
        {
List<BulletConfig> availableWeapons = usableWeapons
    .Where(w => 
        !cards.Any(c => c.type == CardType.UnlockWeapon && c.weaponConfig == w) &&
        !unlockedWeapons.Contains(w)
    )
    .ToList();

            if (availableWeapons.Count > 0)
            {
                BulletConfig newWeapon = availableWeapons[Random.Range(0, availableWeapons.Count)];
                cards.Add(new CardData
                {
                    type = CardType.UnlockWeapon,
                    weaponConfig = newWeapon,
                    title = newWeapon.bulletName
                });
                continue;
            }
        }
        if (active.Count > 0)
        { 
            WeaponData wd = null;
            BuffType chosenBuff = BuffType.FireRate;
            string combination = "";
            int attempts = 0;
            int maxAttempts = 50; 
            do
            {
                wd = active[Random.Range(0, active.Count)];
                BuffType[] possibleBuffs = buffs.ContainsKey(wd.config.bulletName) 
                    ? buffs[wd.config.bulletName] 
                    : new BuffType[] { BuffType.FireRate, BuffType.BulletCount };
                
                chosenBuff = possibleBuffs[Random.Range(0, possibleBuffs.Length)];
                combination = $"{wd.config.bulletName}_{chosenBuff}";
                attempts++;

                if (attempts >= maxAttempts) break; 
            }
            while (usedCombinations.Contains(combination));

            usedCombinations.Add(combination); 

            float value = chosenBuff switch
            {
                BuffType.FireRate => Random.Range(0.85f, 0.95f),
                BuffType.BulletCount => 
                    (wd.config.bulletName == "Kunai" || wd.config.bulletName == "Uzi")
                    ? Random.Range(3, 6) 
                    : Random.Range(1, 3), 
                BuffType.Piercing => Random.Range(1, 2),
                BuffType.ExplosionSize => Random.Range(0.3f, 1f),
                BuffType.Size => Random.Range(0.05f, 0.2f),
                _ => 0
            };

            cards.Add(new CardData
            {
                type = CardType.UpgradeWeapon,
                weaponConfig = wd.config,
                title = wd.config.bulletName,
                buffType = chosenBuff,
                buffValue = value
            });
        }
    }

    return cards;
}

    public void OnCardSelected(CardData card)
    {
        if (card.type == CardType.UnlockWeapon)
        {
            weaponController.AddWeapon(card.weaponConfig);
            unlockedWeapons.Add(card.weaponConfig);
            usableWeapons.Remove(card.weaponConfig);
        }
        else if (card.buffType.HasValue)
        {
            WeaponData wd = weaponController.activeWeapons.Find(w => w.config == card.weaponConfig);
            if (wd != null)
            {
                switch (card.buffType.Value)
                {
                    case BuffType.FireRate: wd.config.fireRate *= card.buffValue; break;
                    case BuffType.BulletCount: wd.config.bulletCount += Mathf.RoundToInt(card.buffValue); break;
                    case BuffType.Piercing: wd.config.piercingCount += Mathf.RoundToInt(card.buffValue); break;
                    case BuffType.ExplosionSize: wd.config.explosionRadius += card.buffValue; break;
                    case BuffType.Size: wd.config.size += card.buffValue; break;
                }

                wd.level++;
            }
            else
            {
                Debug.LogWarning("Buff uygulanamadı! WeaponData bulunamadı!");
            }
        }

        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
