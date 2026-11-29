using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fire : MonoBehaviour
{
    public List<GameObject> bulletPoolList = new List<GameObject>();
    public float fireRate = 0.5f;

    private void Start()
    {
        StartCoroutine(FireBullets());
    }

    IEnumerator FireBullets()
    {
        while (true)
        {
            // Havuzdaki hazır (pasif) olan ilk mermiyi bul ve ateşle
            GameObject bullet = GetAvailableBullet();

            if (bullet != null)
            {
                bullet.SetActive(true);
            }

            yield return new WaitForSeconds(fireRate);
        }
    }

    // Havuzda boşta duran mermiyi bulan yardımcı fonksiyon
    private GameObject GetAvailableBullet()
    {
        for (int i = 0; i < bulletPoolList.Count; i++)
        {
            // Mermi sahne üzerinde aktif değilse (yani kullanılabilir durumdaysa)
            if (!bulletPoolList[i].activeInHierarchy)
            {
                return bulletPoolList[i];
            }
        }

        // Eğer havuzdaki tüm mermiler o an sahnedeyse hiçbir şey yapmaz (null döner)
        return null;
    }
}