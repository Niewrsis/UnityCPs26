using R3;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusPanelController : MonoBehaviour
{
    [SerializeField] private PlayerStatsModel _model;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private int _lowHealthPercentThreshold = 25;
    [SerializeField] private int _spellManaCost = 20;
    [SerializeField] private float _spellCooldownSeconds = 2f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI _manaText;
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private Button _castSpellButton;
    [SerializeField] private GameObject _warningPanel;
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private Image _spellCooldownImage;

    private ReactiveProperty<bool> _isSpellOnCooldown = new(false);

    private void Start()
    {
        _model.HP.Subscribe(hp => _hpText.text = $"HP: {hp}").AddTo(this);
        _model.Mana.Subscribe(mana => _manaText.text = $"Mana: {mana}").AddTo(this);
        _model.Coins.Subscribe(coins => _coinsText.text = $"Coins: {coins}").AddTo(this);

        _model.HP.Subscribe(hp =>
        {
            _hpText.color = hp <= _maxHealth * _lowHealthPercentThreshold / 100f
                ? Color.red
                : Color.white;
        }).AddTo(this);

        var canCast = _model.HP.CombineLatest(_model.Mana, _isSpellOnCooldown,
            (hp, mana, cd) => hp > 0 && mana >= _spellManaCost && !cd);
        canCast.SubscribeToInteractable(_castSpellButton).AddTo(this);

        _model.HP.Select(hp => hp > 0 && hp <= _maxHealth * _lowHealthPercentThreshold / 100f)
            .Subscribe(isLow => _warningPanel.SetActive(isLow))
            .AddTo(this);

        _model.HP.Select(hp => hp <= 0)
            .Subscribe(isGameOver => _gameOverPanel.SetActive(isGameOver))
            .AddTo(this);

        _castSpellButton.OnClickAsObservable().Subscribe(_ => CastSpell()).AddTo(this);

        if (_spellCooldownImage != null)
            _spellCooldownImage.fillAmount = 0f;
    }

    private void CastSpell()
    {
        _model.Mana.Value -= _spellManaCost;
        _isSpellOnCooldown.Value = true;

        Observable.Timer(TimeSpan.FromSeconds(_spellCooldownSeconds))
            .Subscribe(_ => _isSpellOnCooldown.Value = false)
            .AddTo(this);

        if (_spellCooldownImage != null)
        {
            _spellCooldownImage.fillAmount = 1f;
            Observable.Interval(TimeSpan.FromMilliseconds(50))
                .TakeWhile(_ => _isSpellOnCooldown.Value)
                .Subscribe(_ =>
                {
                    _spellCooldownImage.fillAmount -= 0.05f / _spellCooldownSeconds;
                }).AddTo(this);
        }
    }

    public void RestoreMana(int amount) => _model.Mana.Value += amount;
    public void AddCoins(int amount) => _model.Coins.Value += amount;
}