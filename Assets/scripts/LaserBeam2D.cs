using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LaserBeam2D : MonoBehaviour
{
    [Header("Laser Settings")]
    public float maxDistance = 50f;
    public Color beamColor = Color.red;
    public int damageAmount = 50; 

    [Header("Laser Visual Settings")]
    public float startWidth = 0.15f;
    public float endWidth = 0.15f;
    public Material laserMat; 

    private LineRenderer lr;
    private Transform firePoint;
    private bool hasDamaged = false; 

    [SerializeField] private LayerMask hitLayers; 

    void Start()
    {
        PlayerController playerController = FindFirstObjectByType<PlayerController>();
        if (playerController != null)
            firePoint = playerController.firePoint;

        lr = GetComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.2f;
        lr.endWidth = 1.0f;
        lr.numCapVertices = 10;
        lr.numCornerVertices = 10;
        lr.material = laserMat != null ? laserMat : new Material(Shader.Find("Unlit/Color"));
        lr.startColor = beamColor;
        lr.endColor = beamColor;
    }

    void Update()
    {
        if (firePoint == null)
            return;

        Vector3 startPoint = firePoint.position;
        Vector3 endPoint = startPoint + Vector3.up * maxDistance;

        lr.SetPosition(0, startPoint);
        lr.SetPosition(1, endPoint);

        float pulse = Mathf.Sin(Time.time * 10f) * 0.02f;
        lr.startWidth = startWidth + pulse;
        lr.endWidth = endWidth + pulse / 2f;

        if (!hasDamaged)
        {
            hasDamaged = true;
            DamageTargets(startPoint, endPoint);
        }
    }

    void DamageTargets(Vector2 start, Vector2 end)
    {
        
        int layerMask = hitLayers.value != 0 ? hitLayers.value : LayerMask.GetMask("Block", "Boss");

        RaycastHit2D[] hits = Physics2D.RaycastAll(start, Vector2.up, maxDistance, layerMask);

        foreach (RaycastHit2D hit in hits)
        {
            
            Block block = hit.collider.GetComponent<Block>();
            if (block != null && block.ParentColumn != null)
            {
                block.ParentColumn.DealDamage(damageAmount);
                continue;
            }
 
            
            Boss boss = hit.collider.GetComponent<Boss>();
            if (boss != null)
            {
                boss.TakeDamage(damageAmount);
            }
        }
    }
}
