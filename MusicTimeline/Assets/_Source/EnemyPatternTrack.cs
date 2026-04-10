using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Playables;

[TrackColor(0.8f, 0.2f, 0.2f)]
[TrackBindingType(typeof(EnemyController))]
[TrackClipType(typeof(EnemyPatternClip))]
public class EnemyPatternTrack : TrackAsset
{
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        var mixer = ScriptPlayable<EnemyPatternMixer>.Create(graph, inputCount);
        var director = go.GetComponent<PlayableDirector>();

        var mixerBehaviour = mixer.GetBehaviour();
        mixerBehaviour.trackBinding = director.GetGenericBinding(this) as EnemyController;
        mixerBehaviour.clips = GetClips();

        return mixer;
    }
}