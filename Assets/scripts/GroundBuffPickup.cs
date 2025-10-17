using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GroundBuffPickup : MonoBehaviour
{
    [Header("UI References")]
    public Image iconImage;
    public TMP_Text buffTypeText;
    public TMP_Text buffAmountText;
    public Image progressBarUnder;
    public Image progressBarFill; 
 
    [Header("Buff Settings")]
    public BulletConfig targetWeapon; 
    public BuffType buffType;
    public float baseBuffAmount = 1f; 
    public float buffIncrement = 1f; 
    public float maxBuffAmount = 4f; 
    public float sliderFillAmount = 5f; 

    [Header("Visual")]
    public ParticleSystem levelUpEffect;
    public AudioClip levelUpSound;

    private float currentBuffAmount;
    private float currentProgress = 0f;

    private AudioSource audioSource;

    void Start()

    {
         sliderFillAmount = 5f;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        currentBuffAmount = baseBuffAmount;
        
        Invoke(nameof(UpdateUI), 0.1f);
        
        if (progressBarFill != null)
        {
            progressBarFill.fillAmount = 0f;
            progressBarFill.type = Image.Type.Filled;
            progressBarFill.fillMethod = Image.FillMethod.Horizontal;
        }
    }
    void Update()
    {
                    if (transform.position.y < -5f)
    {
        Destroy(gameObject);
    }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
      
        if (other.gameObject.layer == LayerMask.NameToLayer("Bullet"))
        {
            BulletBase bullet = other.GetComponent<BulletBase>();
            if (bullet != null && bullet.config != null)
            {
                AddProgress(bullet.config.damage);
            }
        }

    
        if (other.CompareTag("Player"))
        {
            CollectBuff(other.gameObject);
        }
    }

    void AddProgress(float damage)
    {
        currentProgress += damage;



        if (progressBarFill != null)
        {
            float fillPercent = Mathf.Clamp01(currentProgress / sliderFillAmount);
            Debug.Log(sliderFillAmount);
            progressBarFill.fillAmount = fillPercent;
        }

 
        if (currentProgress >= sliderFillAmount)
        {
            LevelUpBuff();
            currentProgress = 0f;
            if (progressBarFill != null)
                progressBarFill.fillAmount = 0f;
        }
    }

void LevelUpBuff()
{

    if (currentBuffAmount < maxBuffAmount)
    {
        currentBuffAmount = Mathf.Min(currentBuffAmount + buffIncrement, maxBuffAmount);
        UpdateUI();


        if (levelUpEffect != null)
            levelUpEffect.Play();

        if (levelUpSound != null && audioSource != null)
            audioSource.PlayOneShot(levelUpSound);

        Debug.Log($"Buff Level Up! Yeni miktar: {currentBuffAmount}");
    }
    else
    {
    
        currentProgress = sliderFillAmount; 
        if (progressBarFill != null)
            progressBarFill.fillAmount = 1f;

        Debug.Log("Buff maksimuma ulaştı! Artık toplanabilir.");

       

    }
}


    void UpdateUI()
    {
        
        if (iconImage != null && targetWeapon != null && targetWeapon.bulletIcon != null)
        {
            iconImage.sprite = targetWeapon.bulletIcon;
            iconImage.gameObject.SetActive(true);
        }

   
        if (buffTypeText != null)
        {
            buffTypeText.text = buffType switch
            {
                BuffType.FireRate => "Fire Rate",
                BuffType.BulletCount => "Bullet Count",
                BuffType.Piercing => "Piercing",
                BuffType.ExplosionSize => "Explosion Size",
                BuffType.Size => "Size",
                _ => "Unknown"
            };
        }

     
        if (buffAmountText != null)
        {
            buffAmountText.text = buffType switch
            {
                BuffType.FireRate => $"x{currentBuffAmount:F2}",
                BuffType.BulletCount => $"+{Mathf.RoundToInt(currentBuffAmount)}",
                BuffType.Piercing => $"+{Mathf.RoundToInt(currentBuffAmount)}",
                BuffType.ExplosionSize => $"+{currentBuffAmount:F2}",
                BuffType.Size => $"+{currentBuffAmount:F2}",
                _ => currentBuffAmount.ToString()
            };
        }
    }

    void CollectBuff(GameObject player)
    {
       
        WeaponController weaponController = player.GetComponent<WeaponController>();
        if (weaponController == null)
        {
            Debug.LogWarning("Player'da WeaponController bulunamadı!");
            return;
        }

        
        WeaponData weaponData = weaponController.activeWeapons.Find(w => w.config == targetWeapon);
        if (weaponData != null)
        {
            ApplyBuff(weaponData);
            Debug.Log($"{targetWeapon.bulletName} silahına {buffType} buff'ı uygulandı: {currentBuffAmount}");
            
     
                if (transform.parent != null)
        Destroy(transform.parent.gameObject);
    else
        Destroy(gameObject);
        }
        else
        {
            Debug.LogWarning($"{targetWeapon.bulletName} silahı oyuncuda bulunamadı!");
        }
    }

    void ApplyBuff(WeaponData weaponData)
    {
        switch (buffType)
        {
            case BuffType.FireRate:
                weaponData.config.fireRate *= currentBuffAmount;
                break;

            case BuffType.BulletCount:
                weaponData.config.bulletCount += Mathf.RoundToInt(currentBuffAmount);
                break;

            case BuffType.Piercing:
                weaponData.config.piercingCount += Mathf.RoundToInt(currentBuffAmount);
                break;

            case BuffType.ExplosionSize:
                weaponData.config.explosionRadius += currentBuffAmount;
                break;

            case BuffType.Size:
                weaponData.config.size += currentBuffAmount;
                break;
        }

        weaponData.level++;
    }


    void OnValidate()
    {
        if (Application.isPlaying)
            UpdateUI();
    }
}