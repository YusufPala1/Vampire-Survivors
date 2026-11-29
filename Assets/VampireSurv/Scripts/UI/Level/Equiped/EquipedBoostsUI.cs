using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipedBoostsUI : MonoBehaviour
{
    public GameObject GameManager;
    public List<Image> BoostSlots;
    private List<BaseCardData> BoostList = new List<BaseCardData>();
    private void Awake()
    {
        BoostList = GameManager.GetComponent<LevelUp>().EquipedBoosts;
    }
    private void OnEnable()
    {
        UpdateEquipedBoostSlotsUI();
    }

    private void UpdateEquipedBoostSlotsUI()
    {
        if (GameManager == null) return;
        foreach (Image slot in BoostSlots)
        {
            slot.gameObject.SetActive(false);
        }
        if (BoostList.Count > 0)
        {
            for (int i = 0; i < BoostList.Count; i++)
            {
                if (i < 5)
                {
                    BoostSlots[i].gameObject.SetActive(true);
                    BoostSlots[i].sprite = BoostList[i].icon;
                }
            }
        }
    }
}
