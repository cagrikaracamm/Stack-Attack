using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
[System.Serializable]
public class WeaponData
{
    public BulletConfig config;
    public int level;
    [HideInInspector] public float nextFireTime;
    public float defaultFireRate;
    public int defaultBulletCount;
    public int defaultPiercingCount;
    public float defaultExplosionRadius;
    public float defaultSize;

    public WeaponData(BulletConfig cfg)
    {
        config = cfg;
        level = 1;
        nextFireTime = 0f;
        defaultFireRate = cfg.fireRate;
        defaultBulletCount = cfg.bulletCount;
        defaultPiercingCount = cfg.piercingCount;
        defaultExplosionRadius = cfg.explosionRadius;
        defaultSize = cfg.size;
    }
    public void ResetStageBuffs()
    {
        config.fireRate = defaultFireRate;
        config.bulletCount = defaultBulletCount;
        config.piercingCount = defaultPiercingCount;
        config.explosionRadius = defaultExplosionRadius;
        config.size = defaultSize;

        level = 1;
        nextFireTime = 0f;
    }
}


public class WeaponController : MonoBehaviour
{
    [Header("Weapon Setup")]
    public Transform firePoint;
    public List<WeaponData> activeWeapons = new List<WeaponData>();

    public List<WeaponData> allWeapons = new List<WeaponData>();
    private string savePath => Path.Combine(Application.persistentDataPath, "weapon_defaults.json");
    public AudioClip shootSfx;
    public AudioSource audioSource;

    void Start()
    {
        Debug.Log("WeaponController başlatıldı. ActiveWeapons: " + activeWeapons.Count);
        LoadWeaponDefaults();
    }

    void Update()
    {
        foreach (var wd in activeWeapons)
        {
            if (Time.time >= wd.nextFireTime)
            {
                StartCoroutine(FireWeaponBurst(wd));
                wd.nextFireTime = Time.time + wd.config.fireRate;
            }
        }
    }

    public IEnumerator FireWeaponBurst(WeaponData wd)
    {
        if (wd.config == null || wd.config.bulletPrefab == null) yield break;
        
        if (wd.config.bulletName == "Ball") yield break;

        for (int i = 0; i < wd.config.bulletCount; i++)
        {
            GameObject bullet = Instantiate(wd.config.bulletPrefab, firePoint.position, firePoint.rotation);
            float angleOffset = Random.Range(-wd.config.spreadAngle, wd.config.spreadAngle);
            bullet.transform.Rotate(0, 0, angleOffset);

            BulletBase bulletScript = bullet.GetComponent<BulletBase>();
            if (bulletScript != null)
                bulletScript.config = wd.config;

                    if (audioSource != null && shootSfx != null)
        audioSource.PlayOneShot(shootSfx);
            if (i < wd.config.bulletCount - 1)
                yield return new WaitForSeconds(wd.config.bulletInterval);


        }
    }

    public void AddWeapon(BulletConfig newWeapon)
    {
        if (HasWeapon(newWeapon)) return;
        activeWeapons.Add(new WeaponData(newWeapon));
        Debug.Log($"{newWeapon.bulletName} eklendi!");
    }

    public bool HasWeapon(BulletConfig weaponConfig)
    {
        return activeWeapons.Exists(w => w.config == weaponConfig);
    }

    public void ResetAllWeaponsForStage()
    {
        foreach (var wd in activeWeapons)
            wd.ResetStageBuffs();
    }
    [System.Serializable] 
    private class WeaponSave 
    {
        public string bulletName;
        public float fireRate;
        public int bulletCount;
        public int piercingCount;
        public float explosionRadius;
        public float size;
    }

    [System.Serializable]
    private class WeaponSaveList
    {
        public List<WeaponSave> weapons = new List<WeaponSave>();
    }

    public void SaveWeaponDefaults()
    {
        WeaponSaveList saveList = new WeaponSaveList();

        foreach (var wd in allWeapons)
        {
            saveList.weapons.Add(new WeaponSave
            {
                bulletName = wd.config.bulletName,
                fireRate = wd.config.fireRate,
                bulletCount = wd.config.bulletCount,
                piercingCount = wd.config.piercingCount,
                explosionRadius = wd.config.explosionRadius,
                size = wd.config.size
            });
        }

        string json = JsonUtility.ToJson(saveList, true);
        File.WriteAllText(savePath, json);
        Debug.Log("✅ Weapon defaults saved to JSON.");
    }

public void LoadWeaponDefaults()
{
    if (!File.Exists(savePath)) 
    {
        Debug.Log("⚠️ İlk oyun açılışı! Weapon defaults kaydediliyor...");
        SaveWeaponDefaults();
        return;
    }

 
    string json = File.ReadAllText(savePath);
    WeaponSaveList saveList = JsonUtility.FromJson<WeaponSaveList>(json);

    foreach (var wd in allWeapons)
    {
        WeaponSave ws = saveList.weapons.Find(w => w.bulletName == wd.config.bulletName);
        if (ws != null)
        {
            wd.defaultFireRate = ws.fireRate;
            wd.defaultBulletCount = ws.bulletCount;
            wd.defaultPiercingCount = ws.piercingCount;
            wd.defaultExplosionRadius = ws.explosionRadius;
            wd.defaultSize = ws.size;

            wd.ResetStageBuffs();
        }
    }

    Debug.Log("✅ Weapon defaults loaded from JSON.");
}

}

