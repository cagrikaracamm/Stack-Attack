using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public float activeTime = 2f;
    public PlayerController player;
    public bool isActive = false;



    public void ActivateShield()
    {
        isActive = true;
    }

    public void DeactivateShield()
    {
        isActive = false;
    }

private void OnTriggerEnter2D(Collider2D col)
{
    if (col.gameObject.layer == LayerMask.NameToLayer("Block"))
    {
        
        if (col.transform.parent != null)
        {
            Destroy(col.transform.parent.gameObject);
        }
        else
        { 
            
            Destroy(col.gameObject);
        }
    }
}
}
