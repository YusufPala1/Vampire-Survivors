using System;
using UnityEngine;

public class PlayerXP : MonoBehaviour
{
    public int currentLevel = 1;
    int MaxXP;
    public int currentXP = 0;

    public event Action<int, int, int> OnExperienceChanged;
    public event Action OnLevelUp;
    private void Start()
    {
        UpdateMaxXP();

        OnExperienceChanged?.Invoke(currentXP, MaxXP, currentLevel);
    }
    public void AddXP(int incomeXP)
    {
        currentXP += incomeXP;

        while (currentXP >= MaxXP)
        {
            currentXP -= MaxXP;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        UpdateMaxXP();
        OnExperienceChanged?.Invoke(currentXP, MaxXP, currentLevel);
        OnLevelUp?.Invoke();
        print($"<color=green>Tebrikler! Seviye Atladın: {currentLevel}</color>");
    }

    private void UpdateMaxXP()
    {
        MaxXP = currentLevel * 22;
    }
}
