using UnityEngine;

[CreateAssetMenu(fileName = "New Object", menuName = "Data/GeneralXpData")]
public class GeneralXpData : ScriptableObject
{
    public string Title;
    [TextArea] public string Description;
    public Color BackgroundColor;
    public Color TextColor;

}
