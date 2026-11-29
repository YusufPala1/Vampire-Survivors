using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipedCounter : MonoBehaviour
{
    public Image iconImage;
    public List<Image> TipBoxes;
    [Header("Color Palette")]
    public Color filledColor = new Color(1f, 0.82f, 0.1f, 1f); // Dolu: Parlak Sarı
    public Color emptyColor = new Color(0.25f, 0.25f, 0.25f, 0.5f); // bos: Yari saydam
    public void SetupTipBoxes(Sprite icon,int currentStack,int MaxStack)
    {
        gameObject.SetActive(true);
        iconImage.sprite = icon;
        for (int i = 0; i < TipBoxes.Count; i++)
        {
            if (i < MaxStack)
            {
                TipBoxes[i].gameObject.SetActive(true);
                if (i < currentStack)
                    TipBoxes[i].color = filledColor;
                else
                    TipBoxes[i].color = emptyColor;
            }
            else
            {
                TipBoxes[i].gameObject.SetActive(false);
            }
            
        }

    }   
}
