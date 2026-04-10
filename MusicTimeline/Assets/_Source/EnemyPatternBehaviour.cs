using UnityEngine;
using UnityEngine.Playables;

public class EnemyPatternBehaviour : PlayableBehaviour
{
    public EnemyActionType actionType;
    public float actionDurationBeats;
    public GameObject projectilePrefab;
    public float projectileSpeed;
    public int damage;
    public Transform firePoint;

    private EnemyController enemy;
    private MusicClock musicClock;
    private bool actionTriggered;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        enemy = playerData as EnemyController;
        if (enemy == null) return;

        if (musicClock == null)
            musicClock = Object.FindAnyObjectByType<MusicClock>();
        if (musicClock == null) return;

        double currentTime = playable.GetTime();
        double durationSeconds = actionDurationBeats * musicClock.SecondsPerBeat;

        if (!actionTriggered && currentTime >= 0)
        {
            actionTriggered = true;
            ExecuteAction();
        }

        if (actionType == EnemyActionType.Shield)
        {
            enemy.SetShieldActive(currentTime < durationSeconds);
        }
    }

    private void ExecuteAction()
    {
        switch (actionType)
        {
            case EnemyActionType.Shoot:
                enemy.Shoot(projectilePrefab, projectileSpeed, damage, firePoint);
                break;
            case EnemyActionType.Shield:
                enemy.SetShieldActive(true);
                break;
        }
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if (enemy != null && actionType == EnemyActionType.Shield)
            enemy.SetShieldActive(false);
        actionTriggered = false;
    }
}