using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardScript : MonoBehaviour
{
    [Header("UI Elemanları")]
    public TextMeshProUGUI Title;
    public TextMeshProUGUI Description;
    public TextMeshProUGUI Rarity;
    public Image CardIcon;
    public Button CardButton;

    private BaseCardData currentData;
    private LevelUp _levelUpManager;

    public void SetupCard(BaseCardData data, LevelUp manager)
    {
        currentData = data;
        _levelUpManager = manager;

        if (Title != null) Title.text = data.title;
        if (Description != null) Description.text = data.description;

        if (CardIcon != null && data.icon != null)
        {
            CardIcon.sprite = data.icon;
            CardIcon.gameObject.SetActive(true);
        }

        if (CardButton != null)
        {
            Image btnImg = CardButton.GetComponent<Image>();
            if (btnImg != null)
                btnImg.color = data.backgroundColor;

            CardButton.onClick.RemoveAllListeners();
            CardButton.onClick.AddListener(OnCardClicked);
        }
    }

    private void OnCardClicked()
    {
        if (currentData != null && _levelUpManager != null)
        {
            // Polimorfizm: Kart Stat ise ApplyUpgrade, Silah ise EquipWeapon otomatik çalışır
            currentData.ApplyEffect(_levelUpManager);
        }
    }
}