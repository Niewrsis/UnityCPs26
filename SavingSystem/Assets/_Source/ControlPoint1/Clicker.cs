using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class Clicker : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button holdButton;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Asset Keys")]
    [SerializeField] private string buttonSkinKey = "button_skin_default";
    [SerializeField] private string clickSoundKey = "click_sound";
    [SerializeField] private string particlesKey = "click_particles";

    [Header("Clicker Settings")]
    [SerializeField] private int basePointsPerSecond = 10;

    public event Action<int> OnScoreChanged;

    private int totalScore = 0;
    private bool isHolding = false;
    private float holdStartTime;

    private AudioSource audioSource;
    private AssetHandle<Sprite> skinHandle;
    private AssetHandle<AudioClip> soundHandle;
    private AssetHandle<GameObject> particlesHandle;

    private void Start()
    {
        var eventTrigger = holdButton.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();

        var pointerDown = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerDown.eventID = UnityEngine.EventSystems.EventTriggerType.PointerDown;
        pointerDown.callback.AddListener((data) => { StartHolding(); });
        eventTrigger.triggers.Add(pointerDown);

        var pointerUp = new UnityEngine.EventSystems.EventTrigger.Entry();
        pointerUp.eventID = UnityEngine.EventSystems.EventTriggerType.PointerUp;
        pointerUp.callback.AddListener((data) => { StopHolding(); });
        eventTrigger.triggers.Add(pointerUp);

        audioSource = gameObject.AddComponent<AudioSource>();

        UpdateScoreUI();

        StartCoroutine(LoadAssetsRoutine());
    }

    private IEnumerator LoadAssetsRoutine()
    {
        skinHandle = AssetManager.Instance.LoadAsync<Sprite>(buttonSkinKey);
        soundHandle = AssetManager.Instance.LoadAsync<AudioClip>(clickSoundKey);
        particlesHandle = AssetManager.Instance.LoadAsync<GameObject>(particlesKey);

        // Ждём завершения всех загрузок
        yield return new WaitUntil(() => skinHandle.IsDone && soundHandle.IsDone && particlesHandle.IsDone);

        if (skinHandle.IsSuccess)
            holdButton.image.sprite = skinHandle.Asset;
        else
            Debug.LogError($"Failed to load skin: {skinHandle.Error}");

        if (!soundHandle.IsSuccess)
            Debug.LogError($"Failed to load sound: {soundHandle.Error}");

        if (!particlesHandle.IsSuccess)
            Debug.LogError($"Failed to load particles: {particlesHandle.Error}");
    }

    private void Update()
    {
        if (isHolding)
        {
            AddPointsForHolding();
        }
    }

    private void StartHolding()
    {
        isHolding = true;
        holdStartTime = Time.time;
    }

    private void StopHolding()
    {
        isHolding = false;
    }

    private void AddPointsForHolding()
    {
        float holdDuration = Time.time - holdStartTime;
        int pointsToAdd = Mathf.RoundToInt(holdDuration * basePointsPerSecond);

        if (pointsToAdd > 0)
        {
            totalScore += pointsToAdd;
            UpdateScoreUI();
            OnScoreChanged?.Invoke(totalScore);

            PlayClickEffects();
        }
    }

    private void PlayClickEffects()
    {
        if (soundHandle != null && soundHandle.IsSuccess)
            audioSource.PlayOneShot(soundHandle.Asset);

        if (particlesHandle != null && particlesHandle.IsSuccess)
            Instantiate(particlesHandle.Asset, holdButton.transform.position, Quaternion.identity);
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Очки: {totalScore}";
    }

    public int GetTotalScore() => totalScore;
    public void SetTotalScore(int newScore)
    {
        totalScore = newScore;
        UpdateScoreUI();
        OnScoreChanged?.Invoke(totalScore);
    }

    private void OnDestroy()
    {
        skinHandle?.Dispose();
        soundHandle?.Dispose();
        particlesHandle?.Dispose();
    }
}