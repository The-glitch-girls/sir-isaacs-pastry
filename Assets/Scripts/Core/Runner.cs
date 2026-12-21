using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>
    /// Objeto persistente que mueve los tweens, las corrutinas y los
    /// temporizadores (create_tween, create_timer y Timer de Godot).
    /// </summary>
    public class Runner : MonoBehaviour
    {
        static Runner instance;
        static readonly Dictionary<int, WaitForSeconds> waitCache = new Dictionary<int, WaitForSeconds>(32);
        readonly List<Tween> tweens = new List<Tween>(16);
        readonly List<Tween> pending = new List<Tween>(8);

        /// <summary>Returns a cached WaitForSeconds rounded to milliseconds to avoid coroutine allocations.</summary>
        public static WaitForSeconds Wait(float seconds)
        {
            int ms = Mathf.Max(0, Mathf.RoundToInt(seconds * 1000f));
            if (!waitCache.TryGetValue(ms, out var wait))
            {
                wait = new WaitForSeconds(ms * 0.001f);
                waitCache[ms] = wait;
            }
            return wait;
        }

        /// <summary>The shared runner, created on first use and kept across scenes.</summary>
        public static Runner Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("Runner");
                    DontDestroyOnLoad(go);
                    instance = go.AddComponent<Runner>();
                }
                return instance;
            }
        }

        /// <summary>create_tween(): el tween muere si su dueño se destruye.</summary>
        public static Tween Tween(UnityEngine.Object owner = null, bool unscaled = false)
        {
            var t = new Tween(owner, unscaled);
            Instance.pending.Add(t);
            return t;
        }

        /// <summary>
        /// Kills the running and pending tweens bound to an owner, for objects
        /// that are recycled instead of destroyed.
        /// </summary>
        public static void KillTweensOf(UnityEngine.Object owner)
        {
            if (owner == null || instance == null) return;
            var active = instance.tweens;
            for (int i = 0; i < active.Count; i++) if (active[i].Owner == owner) active[i].Kill();
            var queued = instance.pending;
            for (int i = 0; i < queued.Count; i++) if (queued[i].Owner == owner) queued[i].Kill();
        }

        /// <summary>Starts a coroutine on the shared runner.</summary>
        public static Coroutine Run(IEnumerator routine) => Instance.StartCoroutine(routine);

        /// <summary>Stops a coroutine started with Run or After; null is ignored.</summary>
        public static void Stop(Coroutine routine)
        {
            if (routine != null && instance != null) instance.StopCoroutine(routine);
        }

        /// <summary>get_tree().create_timer(seconds).timeout.connect(action)</summary>
        public static Coroutine After(float seconds, Action action, UnityEngine.Object owner = null, bool unscaled = false)
        {
            bool bound = owner != null;
            return Run(AfterRoutine(seconds, action, owner, bound, unscaled));
        }

        static IEnumerator AfterRoutine(float seconds, Action action, UnityEngine.Object owner, bool bound, bool unscaled)
        {
            if (unscaled) yield return new WaitForSecondsRealtime(seconds);
            else yield return Wait(seconds);
            if (bound && owner == null) yield break;
            action?.Invoke();
        }

        /// <summary>Timer de Godot con autostart y one_shot = false.</summary>
        public static TimerHandle Every(float seconds, Action action, UnityEngine.Object owner = null)
        {
            var handle = new TimerHandle();
            handle.routine = Run(EveryRoutine(seconds, action, owner, owner != null, handle));
            return handle;
        }

        static IEnumerator EveryRoutine(float seconds, Action action, UnityEngine.Object owner, bool bound, TimerHandle handle)
        {
            var wait = Wait(seconds);
            while (!handle.Stopped)
            {
                yield return wait;
                if (handle.Stopped || (bound && owner == null)) yield break;
                action?.Invoke();
            }
        }

        void Update()
        {
            if (pending.Count > 0)
            {
                tweens.AddRange(pending);
                pending.Clear();
            }
            if (tweens.Count == 0) return;
            float dt = Time.deltaTime;
            float udt = Time.unscaledDeltaTime;
            for (int i = tweens.Count - 1; i >= 0; i--)
            {
                bool alive;
                try
                {
                    alive = tweens[i].Tick(dt, udt);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    alive = false;
                }
                if (!alive) tweens.RemoveAt(i);
            }
        }
    }

    /// <summary>Handle to a repeating timer started with Every.</summary>
    public class TimerHandle
    {
        internal Coroutine routine;
        /// <summary>Whether Stop was called.</summary>
        public bool Stopped { get; private set; }

        /// <summary>Stops the timer; calling it again does nothing.</summary>
        public void Stop()
        {
            if (Stopped) return;
            Stopped = true;
            Runner.Stop(routine);
        }
    }
}
