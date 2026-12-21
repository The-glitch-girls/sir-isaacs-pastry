using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>
    /// Motor de tweens con la misma semántica que Tween de Godot 4: pasos en
    /// secuencia, set_parallel/parallel, intervalos, callbacks, delays y loops.
    /// Los valores iniciales se capturan cuando arranca cada paso.
    /// </summary>
    public class Tween
    {
        public abstract class Tweener
        {
            internal float delay;
            internal float duration;
            internal Trans trans = Trans.Linear;
            internal Ease ease = Ease.InOut;
            internal bool started;
            internal bool done;

            internal abstract void Begin();
            internal abstract void Apply(float t);

            internal void Reset() { started = false; done = false; }

            /// <summary>Avanza; devuelve true cuando terminó.</summary>
            internal bool Step(float elapsedInStep)
            {
                if (done) return true;
                float local = elapsedInStep - delay;
                if (local < 0f) return false;
                if (!started) { started = true; Begin(); }
                if (duration <= 0f || local >= duration)
                {
                    Apply(1f);
                    done = true;
                    return true;
                }
                Apply(Easing.Apply(trans, ease, local / duration));
                return false;
            }
        }

        public sealed class PropertyTweener<T> : Tweener
        {
            readonly Func<T> getter;
            readonly Action<T> setter;
            readonly Func<T, T, float, T> lerp;
            readonly T to;
            T from;
            bool hasFrom;

            internal PropertyTweener(Func<T> getter, Action<T> setter, T to, float duration, Func<T, T, float, T> lerp)
            {
                this.getter = getter;
                this.setter = setter;
                this.to = to;
                this.duration = duration;
                this.lerp = lerp;
            }

            internal override void Begin() { if (!hasFrom) from = getter(); }

            internal override void Apply(float t)
            {
                try { setter(lerp(from, to, t)); }
                catch (MissingReferenceException) { done = true; }
                catch (NullReferenceException) { done = true; }
            }

            public PropertyTweener<T> SetTrans(Trans value) { trans = value; return this; }
            public PropertyTweener<T> SetEase(Ease value) { ease = value; return this; }
            public PropertyTweener<T> SetDelay(float value) { delay = value; return this; }
            public PropertyTweener<T> From(T value) { from = value; hasFrom = true; return this; }
        }

        sealed class IntervalTweener : Tweener
        {
            internal IntervalTweener(float seconds) { duration = seconds; }
            internal override void Begin() { }
            internal override void Apply(float t) { }
        }

        public sealed class CallbackTweener : Tweener
        {
            readonly Action action;
            internal CallbackTweener(Action action) { this.action = action; }
            internal override void Begin() { }
            internal override void Apply(float t)
            {
                if (t >= 1f) action?.Invoke();
            }
            public CallbackTweener SetDelay(float value) { delay = value; return this; }
        }

        readonly List<List<Tweener>> steps = new List<List<Tweener>>(4);
        readonly UnityEngine.Object owner;
        readonly bool ownerBound;
        bool parallelMode;
        bool nextParallel;
        int loops = 1;
        int loopsDone;
        int stepIndex;
        float stepElapsed;
        bool killed;
        bool finished;

        /// <summary>Usa tiempo real (como PROCESS_MODE_ALWAYS durante la pausa).</summary>
        public bool Unscaled { get; set; }
        public bool IsRunning => !killed && !finished;
        public bool IsValid => !killed;
        /// <summary>Object whose destruction kills the tween (null when unbound).</summary>
        public UnityEngine.Object Owner => owner;
        public event Action Finished;

        internal Tween(UnityEngine.Object owner, bool unscaled)
        {
            this.owner = owner;
            ownerBound = owner != null;
            Unscaled = unscaled;
        }

        public Tween SetParallel(bool parallel = true) { parallelMode = parallel; return this; }
        public Tween Parallel() { nextParallel = true; return this; }

        /// <summary>0 = infinito, igual que set_loops() sin argumentos.</summary>
        public Tween SetLoops(int count = 0) { loops = count; return this; }

        public Tween SetUnscaled(bool value = true) { Unscaled = value; return this; }

        void Add(Tweener tweener)
        {
            bool join = (parallelMode || nextParallel) && steps.Count > 0;
            nextParallel = false;
            if (join) steps[steps.Count - 1].Add(tweener);
            else steps.Add(new List<Tweener> { tweener });
        }

        public PropertyTweener<float> TweenFloat(Func<float> get, Action<float> set, float to, float duration)
        {
            var t = new PropertyTweener<float>(get, set, to, duration, Mathf.LerpUnclamped);
            Add(t);
            return t;
        }

        public PropertyTweener<Vector2> TweenVector2(Func<Vector2> get, Action<Vector2> set, Vector2 to, float duration)
        {
            var t = new PropertyTweener<Vector2>(get, set, to, duration, Vector2.LerpUnclamped);
            Add(t);
            return t;
        }

        public PropertyTweener<Vector3> TweenVector3(Func<Vector3> get, Action<Vector3> set, Vector3 to, float duration)
        {
            var t = new PropertyTweener<Vector3>(get, set, to, duration, Vector3.LerpUnclamped);
            Add(t);
            return t;
        }

        public PropertyTweener<Color> TweenColor(Func<Color> get, Action<Color> set, Color to, float duration)
        {
            var t = new PropertyTweener<Color>(get, set, to, duration, Color.LerpUnclamped);
            Add(t);
            return t;
        }

        public Tween Interval(float seconds)
        {
            Add(new IntervalTweener(seconds));
            return this;
        }

        public CallbackTweener Callback(Action action)
        {
            var t = new CallbackTweener(action);
            Add(t);
            return t;
        }

        public void Kill()
        {
            killed = true;
        }

        /// <summary>Para usar con yield return en corrutinas (await tween.finished).</summary>
        public IEnumerator Wait()
        {
            while (IsRunning) yield return null;
        }

        /// <summary>Lo llama TweenRunner cada frame. Devuelve false cuando hay que quitarlo.</summary>
        internal bool Tick(float scaledDelta, float unscaledDelta)
        {
            if (killed) return false;
            if (ownerBound && owner == null) { killed = true; return false; }
            if (steps.Count == 0) { Finish(); return false; }

            stepElapsed += Unscaled ? unscaledDelta : scaledDelta;
            // Varios pasos de duración cero pueden completarse en el mismo frame
            int guard = 0;
            while (stepIndex < steps.Count && guard++ < 1000)
            {
                var step = steps[stepIndex];
                bool allDone = true;
                float stepLength = 0f;
                for (int i = 0; i < step.Count; i++)
                {
                    var tw = step[i];
                    if (!tw.Step(stepElapsed)) allDone = false;
                    if (killed) return false;
                    float end = tw.delay + tw.duration;
                    if (end > stepLength) stepLength = end;
                }
                if (!allDone) return true;
                stepElapsed = Mathf.Max(0f, stepElapsed - stepLength);
                stepIndex++;
            }

            loopsDone++;
            if (loops == 0 || loopsDone < loops)
            {
                stepIndex = 0;
                for (int s = 0; s < steps.Count; s++) { var st = steps[s]; for (int i = 0; i < st.Count; i++) st[i].Reset(); }
                return true;
            }
            Finish();
            return false;
        }

        void Finish()
        {
            if (finished) return;
            finished = true;
            Finished?.Invoke();
        }
    }
}
