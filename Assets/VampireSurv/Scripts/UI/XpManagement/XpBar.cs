using System;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class XpBar : MonoBehaviour
{
    public PlayerXP playerXP;
    public Slider _XpBar;
    public TextMeshProUGUI XpStatus;

    private void Awake()
    {
        _XpBar = GetComponent<Slider>();
    }
    private void Start()
    {
        playerXP.OnExperienceChanged += HandleOnLevelChanged;
    }
    private void Update()
    {
        XpStatus.text = "Lvl "+playerXP.currentLevel;
        _XpBar.value = playerXP.currentXP ;
    }
    private void HandleOnLevelChanged(int currentXp, int maxXp, int level)
    {
        _XpBar.minValue = 0;
        _XpBar.value = currentXp;
        _XpBar.maxValue = maxXp;
    }
    private void OnDestroy()
    {
        if (playerXP != null)
        {
            playerXP.OnExperienceChanged -= HandleOnLevelChanged;
        }
    }
}
