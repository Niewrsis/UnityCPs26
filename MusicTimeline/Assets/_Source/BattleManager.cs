using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    [SerializeField] private PlayableDirector timelineDirector;
    [SerializeField] private MusicClock musicClock;
    [SerializeField] private PlayerController player;
    [SerializeField] private EnemyController enemy;
    [SerializeField] private GameObject battleResultPanel;
    [SerializeField] private Text resultText;

    private bool battleEnded;

    private void Awake() => Instance = this;

    private void Start()
    {
        battleResultPanel.SetActive(false);
        timelineDirector.Play();
        musicClock.StartMusic();

        player.OnDeath.AddListener(() => EndBattle(false));
        enemy.OnDeath.AddListener(() => EndBattle(true));
        timelineDirector.stopped += OnTimelineFinished;
    }

    private void OnTimelineFinished(PlayableDirector director)
    {
        if (!battleEnded)
        {
            bool playerWon = player.CurrentHealth > enemy.CurrentHealth;
            EndBattle(playerWon);
        }
    }

    public void EndBattle(bool playerWon)
    {
        if (battleEnded) return;
        battleEnded = true;

        timelineDirector.Pause();
        musicClock.enabled = false;
        player.enabled = false;
        enemy.enabled = false;

        battleResultPanel.SetActive(true);
        resultText.text = playerWon ? "WIN!" : "LOSE...";
    }
}