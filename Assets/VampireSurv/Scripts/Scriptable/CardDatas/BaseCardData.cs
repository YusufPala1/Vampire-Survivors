using UnityEngine;

public abstract class BaseCardData : ScriptableObject
{
    [Header("Base Card Info")]
    public string title;
    [TextArea] public string description;
    public Sprite icon;
    public Color backgroundColor = Color.white;
    public Color textColor = Color.black;

    // Her kart kendi etkisini kendisi tetikler
    public abstract void ApplyEffect(LevelUp manager);
}