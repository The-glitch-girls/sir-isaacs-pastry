using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>
    /// A tiny AnimationPlayer: value tracks with linear keys (transition 1),
    /// sampled every frame. Before the first key a track keeps its first value
    /// and after the last key its last value, as in Godot.
    /// </summary>
    public class KeyframeAnimation
    {
        interface ITrack { void Sample(float t); }

        class Track<T> : ITrack
        {
            public float[] times;
            public T[] values;
            public Func<T, T, float, T> lerp;
            public Action<T> set;

            public void Sample(float t)
            {
                if (times.Length == 0) return;
                if (t <= times[0]) { set(values[0]); return; }
                for (int i = 1; i < times.Length; i++)
                {
                    if (t > times[i]) continue;
                    float span = times[i] - times[i - 1];
                    float k = span <= 0f ? 1f : (t - times[i - 1]) / span;
                    set(lerp(values[i - 1], values[i], k));
                    return;
                }
                set(values[values.Length - 1]);
            }
        }

        readonly List<ITrack> tracks = new List<ITrack>();
        public float Length { get; }
        public event Action Finished;

        public KeyframeAnimation(float length) { Length = length; }

        public KeyframeAnimation Vector2(Action<Vector2> set, float[] times, Vector2[] values)
        {
            tracks.Add(new Track<Vector2> { times = times, values = values, set = set, lerp = UnityEngine.Vector2.Lerp });
            return this;
        }

        public KeyframeAnimation Color(Action<Color> set, float[] times, Color[] values)
        {
            tracks.Add(new Track<Color> { times = times, values = values, set = set, lerp = UnityEngine.Color.Lerp });
            return this;
        }

        public KeyframeAnimation Float(Action<float> set, float[] times, float[] values)
        {
            tracks.Add(new Track<float> { times = times, values = values, set = set, lerp = Mathf.Lerp });
            return this;
        }

        public void Seek(float t)
        {
            foreach (var track in tracks) track.Sample(t);
        }

        /// <summary>anim.play(): runs on a component's coroutine and raises Finished at the end.</summary>
        public Coroutine Play(MonoBehaviour host) => host.StartCoroutine(Run(host));

        IEnumerator Run(MonoBehaviour host)
        {
            float t = 0f;
            Seek(0f);
            while (t < Length)
            {
                yield return null;
                if (host == null) yield break;
                t += Time.deltaTime;
                Seek(Mathf.Min(t, Length));
            }
            Finished?.Invoke();
        }
    }
}
