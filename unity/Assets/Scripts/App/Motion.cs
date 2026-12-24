using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Cubewise
{
    /* How things move: on springs, as things with weight do, never on a timer's straight line. A spring is told how long
       it takes and how much it bounces (0 none, 0.15 a little, 0.3 plainly). What fades never bounces. With the phone's
       "reduce motion" on, nothing travels or bounces: it fades. */
    public static class Motion
    {
        /* asked of the phone once, at the start */
        public static bool Calm;

        /* How often the page is drawn, which is nearly all the work the app does. On a page nobody touches only slow
           things move: a cube going round, light drifting, a ring spreading. Thirty times a second they go about a dot at
           a time, and drawing them oftener shows nobody more. So that's all they get, until something moves fast and says
           so here, in every frame it does (Quick), or a finger is down: from that very frame each one is drawn again.
           Only drawing is left out: touches are looked for in every frame, so none is ever late. */
        const float slow = 30, after = 0.4f;
        static float until;

        public static void Quick()
        {
            until = Time.unscaledTime + after;
            OnDemandRendering.renderFrameInterval = 1;
        }

        /* Whether this frame is one that's drawn. What moves slowly on a page waits for one: moved in between, nobody sees
           it, and the page is laid out again each time. */
        public static bool Seen => OnDemandRendering.willCurrentFrameRender;

        /* Asked once a frame, before anything in it has moved: every how many frames is one drawn. Never on Android: there
           a frame that isn't drawn isn't waited for either, so frames seem to take no time, hundreds of them were left out,
           and then the engine did wait for them all: the app stood still for seconds (a 120 Hz Samsung, 24 Dec 2026).
           Elsewhere no more are ever left out than a screen at its fastest needs. */
        public static void Rest()
        {
#if !UNITY_ANDROID || UNITY_EDITOR
            if (Time.unscaledTime < until) return;
            int most = Mathf.RoundToInt(Application.targetFrameRate / slow);
            OnDemandRendering.renderFrameInterval = Mathf.Clamp(Mathf.RoundToInt(1 / (slow * Time.smoothDeltaTime)), 1, Mathf.Max(1, most));
#endif
        }

        /* from 0 to 1 on a spring; "set" may be given more than 1 on the way if it bounces */
        public static Coroutine Spring(MonoBehaviour host, float seconds, float bounce, Action<float> set, float wait = 0, Action then = null) =>
            host && host.isActiveAndEnabled ? host.StartCoroutine(Springing(seconds, Calm ? 0 : bounce, set, wait, then)) : Now(set, then);

        static Coroutine Now(Action<float> set, Action then) { set(1); then?.Invoke(); return null; }

        static IEnumerator Springing(float seconds, float bounce, Action<float> set, float wait, Action then)
        {
            set(0);
            if (wait > 0) yield return new WaitForSeconds(wait);
            /* a weight of 1 on a spring that would swing once in "seconds", held back so it bounces only so much */
            float swing = 2 * Mathf.PI / seconds, stiff = swing * swing, hold = 2 * (1 - bounce) * swing;
            float at = 0, speed = 0;
            for (float time = 0; time < seconds * 3; time += Time.deltaTime)
            {
                /* in small steps, so a slow frame doesn't throw it */
                float left = Mathf.Min(Time.deltaTime, 0.05f);
                while (left > 0)
                {
                    float step = Mathf.Min(left, 0.004f);
                    speed += (stiff * (1 - at) - hold * speed) * step;
                    at += speed * step;
                    left -= step;
                }
                if (Mathf.Abs(1 - at) < 0.001f && Mathf.Abs(speed) < 0.01f) break;
                Quick();
                set(at);
                yield return null;
            }
            set(1);
            then?.Invoke();
        }

        /* comes into being: from a little small and clear to whole */
        public static void Arrive(RectTransform rect, float wait = 0, float from = 0.86f)
        {
            var host = rect.GetComponentInParent<Page>();
            if (!host || App.Auto) return;
            var group = rect.GetComponent<CanvasGroup>() ?? rect.gameObject.AddComponent<CanvasGroup>();
            /* a key may be switched off on its way in, and stays faint then */
            var key = rect.GetComponent<Pressable>();
            float whole = key ? 1 : group.alpha;
            Spring(host, 0.42f, 0.28f, part =>
            {
                if (!rect) return;
                if (!Calm) rect.localScale = Vector3.one * Mathf.LerpUnclamped(from, 1, part);
            }, wait);
            Spring(host, 0.2f, 0, part => { if (group) group.alpha = (key && key.Off ? Pressable.Faint : whole) * Mathf.Clamp01(part); }, wait);
        }

        /* a nudge that says "look here" or "done": bigger for a moment, then itself again */
        public static void Pop(RectTransform rect, float much = 0.12f)
        {
            var host = rect.GetComponentInParent<Page>();
            if (!host || Calm || App.Auto) return;
            Spring(host, 0.4f, 0.4f, part => { if (rect) rect.localScale = Vector3.one * (1 + much * (1 - part)); });
        }
    }

    /* A weight on a spring that can be sent somewhere new at any moment, as a finger does. */
    public struct Sprung
    {
        public float At, Speed;
        readonly float stiff, hold;

        public Sprung(float at, float seconds, float bounce)
        {
            At = at; Speed = 0;
            float swing = 2 * Mathf.PI / seconds;
            stiff = swing * swing; hold = 2 * (1 - (Motion.Calm ? 0 : bounce)) * swing;
        }

        public float Towards(float goal, float passed)
        {
            Motion.Quick();
            passed = Mathf.Min(passed, 0.05f);
            while (passed > 0)
            {
                float step = Mathf.Min(passed, 0.004f);
                Speed += (stiff * (goal - At) - hold * Speed) * step;
                At += Speed * step;
                passed -= step;
            }
            return At;
        }
    }
}
