using R3;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthMedkitController : MonoBehaviour
{
    [SerializeField] private PlayerStatsModel _model;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _lowHealthThreshold = 30;
    [SerializeField] private int _medkitHealAmount = 25;

    [Header("UI")]
    [SerializeField] private Button _healButton;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI _medkitsText;
    [SerializeField] private GameObject _warningPanel;
    [SerializeField] private GameObject _gameOverPanel;

    private void Start()
    {
        _model.HP.Subscribe(hp => _hpText.text = $"HP: {hp}").AddTo(this);
        _model.Medkits.Subscribe(count => _medkitsText.text = $"Medkits: {count}").AddTo(this);

        var canHeal = _model.HP.CombineLatest(_model.Medkits,
            (hp, meds) => hp > 0 && hp < _maxHealth && meds > 0);
        canHeal.SubscribeToInteractable(_healButton).AddTo(this);

        _model.HP.Select(hp => hp > 0 && hp <= _lowHealthThreshold)
            .Subscribe(isLow => _warningPanel.SetActive(isLow))
            .AddTo(this);

        _model.HP.Select(hp => hp <= 0)
            .Subscribe(isGameOver => _gameOverPanel.SetActive(isGameOver))
            .AddTo(this);

        _healButton.OnClickAsObservable().Subscribe(_ => Heal()).AddTo(this);
    }

    private void Heal()
    {
        int newHp = Mathf.Min(_model.HP.Value + _medkitHealAmount, _maxHealth);
        _model.HP.Value = newHp;
        _model.Medkits.Value--;
    }

    public void TakeDamage(int amount)
    {
        _model.HP.Value = Mathf.Max(0, _model.HP.Value - amount);
    }
}