using UnityEngine;

[CreateAssetMenu(fileName = "BulletConfig", menuName = "Bullets/Bullet Config")]
public class BulletConfig : ScriptableObject
{
    [Header("Visuals")]
    public string bulletName;
    public Sprite bulletIcon;
    public GameObject bulletPrefab;

    [Header("Stats")]
    public float speed = 10f;
    public int damage = 10;
    public float lifetime = 3f;

    [Header("Piercing")] 
    public int piercingCount = 0;  

    [Header("Spread & Burst")]
    [Range(0f, 30f)] public float spreadAngle = 0f;
    public int bulletCount = 1;
    public float bulletInterval = 0.1f;

    [Header("Weapon Stats")]
    public float fireRate = 1f;

    [Header("Movement")]
    public BulletMovementType movementType;
    public float waveFrequency = 5f;
    public float waveAmplitude = 2f;
    public float speedMultiplier = 1f;

    [Header("Explosion")]
    public bool canExplode = false;
    public float explosionRadius = 2f;
    public int explosionDamage = 1;
    public GameObject explosionEffectPrefab;

    [Header("Size")]
    [Range(0.1f, 5f)] public float size = 1f;

    [Header("Upgrade Info")]
    [TextArea]
    public string description;
}
