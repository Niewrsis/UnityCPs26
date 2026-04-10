using R3;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatsModel", menuName = "R3 Demo/Player Stats Model")]
public class PlayerStatsModel : ScriptableObject
{
    [Header("Initial Values")]
    [SerializeField] private int _initialHealth = 100;
    [SerializeField] private int _initialMana = 100;
    [SerializeField] private int _initialCoins = 0;
    [SerializeField] private int _initialMedkits = 3;

    public ReactiveProperty<int> HP { get; private set; }
    public ReactiveProperty<int> Mana { get; private set; }
    public ReactiveProperty<int> Coins { get; private set; }
    public ReactiveProperty<int> Medkits { get; private set; }

    public void Initialize()
    {
        HP = new ReactiveProperty<int>(_initialHealth);
        Mana = new ReactiveProperty<int>(_initialMana);
        Coins = new ReactiveProperty<int>(_initialCoins);
        Medkits = new ReactiveProperty<int>(_initialMedkits);
    }

    private void OnEnable()
    {
        Initialize();
    }
}