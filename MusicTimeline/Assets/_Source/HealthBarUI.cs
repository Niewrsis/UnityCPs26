using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private CombatCharacter character;

    private void Start()
    {
        if (character != null)
        {
            character.OnHealthChanged.AddListener(UpdateBar);
            UpdateBar(character.CurrentHealth, character.CurrentHealth);
        }
    }

    private void UpdateBar(int current, int max)
    {
        if (slider != null)
        {
            slider.maxValue = max;
            slider.value = current;
        }
    }

    private void OnDestroy()
    {
        if (character != null)
            character.OnHealthChanged.RemoveListener(UpdateBar);
    }
}