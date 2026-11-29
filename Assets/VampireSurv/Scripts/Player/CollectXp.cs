using UnityEngine;

public class CollectXp : MonoBehaviour
{
    public XpList _XpList;
    public MagnetSpeedData magnetSpeedData;
    public MagnetRangeData magnetRangeData;
    private float magnetSpeed;
    private float magnetRange;
    
    private void Update()
    {
        magnetSpeed = magnetSpeedData.MagnetSpeed;
        magnetRange = magnetRangeData.range;
        if(magnetRangeData.collectedCount == 5)
        {
            magnetRangeData.range = Mathf.Infinity;
        }
        Magnet();
    }

    private void Magnet()
    {
        if (_XpList.AllXpList.Count == 0)return;
        for (int i = 0; i < _XpList.AllXpList.Count; i++)
        {
            GameObject xp = _XpList.AllXpList[i];
            float sqrDistance = ((Vector2)xp.transform.position - (Vector2)transform.position).sqrMagnitude;
            if(sqrDistance < magnetRange)
            {
                xp.transform.position = Vector2.MoveTowards(xp.transform.position,transform.position, magnetSpeed * Time.deltaTime);
            }
        }
    }
}