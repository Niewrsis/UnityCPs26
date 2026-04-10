using UnityEngine;

public class PlayerController : CombatCharacter
{
    [SerializeField] private int baseDamage = 10;
    [SerializeField] private float tempoWindow = 0.15f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float projectileSpeed = 8f;

    private EnemyController enemy;
    private TempoIndicator tempoIndicator;
    private bool isInTempoWindow;

    protected override void Start()
    {
        base.Start();

        if (enemy == null)
        {
            GameObject enemyObj = GameObject.FindGameObjectWithTag("Enemy");
            if (enemyObj != null)
                enemy = enemyObj.GetComponent<EnemyController>();
            else
                Debug.LogError("Enemy not found! Assign manually or set tag 'Enemy'.");
        }

        if (tempoIndicator == null)
            tempoIndicator = FindAnyObjectByType<TempoIndicator>();
    }
    private void Update()
    {
        if (musicClock != null && musicClock.IsPlaying)
        {
            CheckTempoWindow();
            tempoIndicator?.UpdateTempoState(isInTempoWindow);
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            Attack();

        if (Input.GetKeyDown(KeyCode.E))
            ActivateShield();
    }

    private void CheckTempoWindow()
    {
        double timeToNextBeat = musicClock.GetTimeToNextBeat();
        isInTempoWindow = timeToNextBeat <= tempoWindow || timeToNextBeat >= (musicClock.SecondsPerBeat - tempoWindow);
    }

    private void Attack()
    {
        if (enemy == null) return;

        int finalDamage = isInTempoWindow ? baseDamage * 2 : baseDamage;
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile projComponent = projectile.GetComponent<Projectile>();

        if (projComponent != null)
        {
            projComponent.Initialize(enemy.transform, projectileSpeed, finalDamage, true);
        }

        Debug.Log($"Player attacks! Damage: {finalDamage} {(isInTempoWindow ? "(TEMPO!)" : "")}");
    }

    protected override void Die()
    {
        BattleManager.Instance?.EndBattle(false);
        enabled = false;
    }
}