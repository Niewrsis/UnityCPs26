using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class EnemyPatternClip : PlayableAsset, ITimelineClipAsset
{
    public EnemyActionType actionType;
    public float actionDurationBeats = 1f;
    public GameObject projectilePrefab;
    public float projectileSpeed = 5f;
    public int damage = 10;
    public ExposedReference<Transform> firePoint;

    public ClipCaps clipCaps => ClipCaps.None;

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<EnemyPatternBehaviour>.Create(graph);
        var behaviour = playable.GetBehaviour();

        behaviour.actionType = actionType;
        behaviour.actionDurationBeats = actionDurationBeats;
        behaviour.projectilePrefab = projectilePrefab;
        behaviour.projectileSpeed = projectileSpeed;
        behaviour.damage = damage;
        behaviour.firePoint = firePoint.Resolve(graph.GetResolver());

        return playable;
    }
}

public enum EnemyActionType
{
    Shoot,
    Shield,
    Idle
}