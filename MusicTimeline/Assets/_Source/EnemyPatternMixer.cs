using UnityEngine.Playables;
using UnityEngine.Timeline;
using System.Collections.Generic;

public class EnemyPatternMixer : PlayableBehaviour
{
    public EnemyController trackBinding;
    public IEnumerable<TimelineClip> clips;

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if (trackBinding == null) return;

        int inputCount = playable.GetInputCount();
        for (int i = 0; i < inputCount; i++)
        {
            var inputPlayable = (ScriptPlayable<EnemyPatternBehaviour>)playable.GetInput(i);
            if (inputPlayable.IsValid())
            {
                inputPlayable.GetBehaviour().ProcessFrame(inputPlayable, info, trackBinding);
            }
        }
    }
}