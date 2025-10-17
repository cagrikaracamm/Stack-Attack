using UnityEngine;
using System.Collections.Generic;

public class BulletDuplicator : MonoBehaviour
{
    public float moveSpeed = 0.5f;
    public Vector2 duplicateOffset = new Vector2(0.3f, 0f);

    private Rigidbody2D rb;
    private HashSet<BulletBase> duplicatedBullets = new HashSet<BulletBase>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.down * moveSpeed;
    }

    void Update()
    {
        rb.linearVelocity = Vector2.down * moveSpeed;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        BulletBase bullet = col.GetComponent<BulletBase>();
        if (bullet == null) return;

        if (duplicatedBullets.Contains(bullet)) return;
        duplicatedBullets.Add(bullet);

        DuplicateBullet(bullet);
    }
 
    void DuplicateBullet(BulletBase original)
    {
        Vector2 spawnPos = (Vector2)original.transform.position + duplicateOffset;
        GameObject newBullet = Instantiate(original.gameObject, spawnPos, original.transform.rotation);

         
        newBullet.transform.localScale = original.transform.localScale;
        newBullet.GetComponent<Rigidbody2D>().linearVelocity = original.GetComponent<Rigidbody2D>().linearVelocity;

         
        duplicatedBullets.Add(newBullet.GetComponent<BulletBase>());
    }
}
