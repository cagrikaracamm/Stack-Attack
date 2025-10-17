using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCard : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Image iconImage; 
    public Button button;

    private CardData cardData;
    private UpgradeSystem upgradeSystem;

    public void Setup(CardData card, UpgradeSystem system)
    {
        cardData = card;
        upgradeSystem = system;

        titleText.text = card.title;


        if (card.type == CardType.UpgradeWeapon && card.buffType.HasValue)
        {
            string desc = card.buffType.Value switch
            {
                BuffType.FireRate => $"FireRate x{card.buffValue:F2}",
                BuffType.BulletCount => $"BulletCount +{Mathf.RoundToInt(card.buffValue)}",
                BuffType.Piercing => $"Piercing +{Mathf.RoundToInt(card.buffValue)}",
                BuffType.ExplosionSize => $"ExplosionSize +{card.buffValue:F2}",
                BuffType.Size => $"Size +{card.buffValue:F2}",
                _ => ""
            };
            descriptionText.text = desc;
        }
        else
        {
            descriptionText.text = card.type == CardType.UnlockWeapon ? "Yeni silah aç!" : "";
        }

        
        
  if (iconImage != null && card.weaponConfig != null && card.weaponConfig.bulletIcon != null)
{
    iconImage.sprite = card.weaponConfig.bulletIcon;
    iconImage.gameObject.SetActive(true);
}
else if (iconImage != null)
{
    iconImage.gameObject.SetActive(false); 
}


        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => OnCardClicked());
    }

    void OnCardClicked()
    {
        if (upgradeSystem != null && cardData != null)
            upgradeSystem.OnCardSelected(cardData);
    }
}
