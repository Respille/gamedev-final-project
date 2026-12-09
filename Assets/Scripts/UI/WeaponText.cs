using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class WeaponText : MonoBehaviour
{
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        EventSystem.LevelStartEvent += UpdateText;
        EventSystem.WeaponChangeEvent += UpdateText;
    }

    private void OnDisable()
    {
        EventSystem.LevelStartEvent -= UpdateText;
        EventSystem.WeaponChangeEvent -= UpdateText;
    }

    private void UpdateText()
    {
        text.SetText($"Current Weapon: {Player.GetWeapon()}");
    }
}
