using UnityEngine;

public class CollectibleDrops : MonoBehaviour
{
    
    public virtual void ApplyEffect(GameObject target)
    {
        
    }
    public virtual void DestroyCollectibleDrop()
    {
        gameObject.SetActive(false);
    }
}
