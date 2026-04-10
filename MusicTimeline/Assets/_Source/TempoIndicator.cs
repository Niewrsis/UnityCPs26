using UnityEngine;
using UnityEngine.UI;

public class TempoIndicator : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Color tempoColor = Color.green;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private float pulseSpeed = 8f;

    private bool isInTempo;
    private float pulsePhase;

    private void Start()
    {
        if (iconImage == null)
            iconImage = GetComponent<Image>();
    }

    public void UpdateTempoState(bool inTempo)
    {
        if (isInTempo != inTempo)
        {
            isInTempo = inTempo;
            Debug.Log($"Tempo state changed: {isInTempo}");
        }
    }

    private void Update()
    {
        pulsePhase += Time.deltaTime * pulseSpeed;
        float alpha = isInTempo ? 0.7f + Mathf.Sin(pulsePhase) * 0.3f : 0.5f;

        iconImage.color = Color.Lerp(iconImage.color,
            isInTempo ? tempoColor : normalColor,
            Time.deltaTime * 12f);

        Color finalColor = iconImage.color;
        finalColor.a = alpha;
        iconImage.color = finalColor;

        if (isInTempo)
            iconImage.transform.localScale = Vector3.one * (1f + Mathf.Sin(pulsePhase * 2f) * 0.1f);
        else
            iconImage.transform.localScale = Vector3.Lerp(iconImage.transform.localScale, Vector3.one, Time.deltaTime * 10f);
    }
}