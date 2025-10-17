using UnityEngine;
using System.Collections;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 20f;

    [Header("Weapon")]
    public BulletConfig currentWeapon;
    public Transform firePoint;
    public WeaponController weaponController;

    private float shootTimer;

    [Header("Super Charge")]
    public GameObject superChargePrefab;  
    public float superChargeTime = 15f;   
    private float superChargeTimer = 0f;
    public static bool superChargeReady = false;
    public TextMeshProUGUI superChargeText;
    public PlayerShield shield;
    public AudioClip shootSfx; 
public AudioSource audioSource; 
    void Start()
    {
        if (currentWeapon != null && weaponController != null)
            weaponController.AddWeapon(currentWeapon);
    }

    void Update()
    {
        shootTimer += Time.deltaTime;
          if (superChargeReady && superChargeText != null && !superChargeText.gameObject.activeSelf)
        {
            superChargeText.gameObject.SetActive(true);
            StartCoroutine(BlinkText());
        }
        else if (!superChargeReady && superChargeText != null)
        {
            superChargeText.gameObject.SetActive(false);
            StopCoroutine(BlinkText());
        }

#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.Space) && shootTimer >= currentWeapon.fireRate)
        {
            Shoot();
            shootTimer = 0f;
        }
#endif

        if (Input.touchCount > 0 || Input.GetMouseButton(0))
        {
            Vector3 world = Input.touchCount > 0 ?
                Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position) :
                Camera.main.ScreenToWorldPoint(Input.mousePosition);

            world.z = 0;
            MoveTo(world.x);

            if (shootTimer >= currentWeapon.fireRate)
            {
                Shoot();
                shootTimer = 0f;
            }
        }

        HandleSuperCharge();
    }

    void MoveTo(float worldX) 
    {
        float camHeight = Camera.main.orthographicSize * 2f;
        float camWidth = camHeight * Camera.main.aspect;
        float left = -camWidth / 2f + 0.5f;
        float right = camWidth / 2f - 0.5f;

        float clamped = Mathf.Clamp(worldX, left, right);
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, clamped, Time.deltaTime * moveSpeed);
        transform.position = pos;
    }

void Shoot()
{
    if (currentWeapon == null || currentWeapon.bulletPrefab == null || firePoint == null)
        return;

    
    if (audioSource != null && shootSfx != null)
        audioSource.PlayOneShot(shootSfx);

    WeaponData wd = weaponController.activeWeapons.Find(w => w.config == currentWeapon);
    if (wd == null) return;

    int count = wd.config.bulletCount;
    float spacing = 0.5f; 

    
    if (count == 1)
    {
        SpawnBullet(firePoint.position);
        return;
    }

    
    float totalWidth = (count - 1) * spacing;
    float startX = -totalWidth / 2f;

    for (int i = 0; i < count; i++)
    {
        Vector3 offset = new Vector3(startX + i * spacing, 0, 0);
        Vector3 spawnPos = firePoint.position + offset;
        SpawnBullet(spawnPos);
    }
}


    private IEnumerator WaitNextBullet(float interval)
    {
        yield return new WaitForSeconds(interval);
    }
void SpawnBullet(Vector3 position)
{
    GameObject bullet = Instantiate(currentWeapon.bulletPrefab, position, Quaternion.identity);
    bullet.transform.up = Vector2.up;

    BulletBase bulletScript = bullet.GetComponent<BulletBase>();
    if (bulletScript != null)
        bulletScript.config = currentWeapon;
}
    void HandleSuperCharge()
    {
        bool isHolding = Input.touchCount > 0 || Input.GetMouseButton(0);

        if (isHolding)
        {
            if (!superChargeReady)
            {
                superChargeTimer += Time.deltaTime;
                if (superChargeTimer >= superChargeTime)
                {
                    superChargeReady = true;

                }
            }
        }
        else
        {
            
            if (superChargeReady)
            {
                StartCoroutine(UseSuperCharge());
                superChargeReady = false;
                superChargeTimer = 0f;
            }
        }
    }
private IEnumerator UseSuperCharge()
{
    if (superChargePrefab == null)
    {
        Debug.LogWarning("⚠️ SuperCharge prefab atanmadı!");
        yield break; 
    }

    
    GameObject laser = Instantiate(superChargePrefab, firePoint.position, Quaternion.identity);
 

    
    yield return new WaitForSeconds(1f);

    if (laser != null)
        Destroy(laser);
}

    private IEnumerator BlinkText()
    {
        while (superChargeReady)
        {
            superChargeText.enabled = !superChargeText.enabled; 
            yield return new WaitForSeconds(1f); 
        }
        superChargeText.enabled = false; 
    } 
    public void AddSuperCharge(float amount)
    {
        superChargeReady = true;

    }
}
