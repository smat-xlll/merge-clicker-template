using System;
using System.Collections;
using UnityEngine;
using TMPro;
using System.Security.Cryptography;

[Serializable]
public class ScaleAnimation
{
    [SerializeField] private float duration = 1f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.Constant(0,1,1);
    [Header("Effect")]
    [SerializeField] private ParticleSystem earnParticle; 

    private Transform transform;
    private Coroutine animationRoutine;
    private Vector2 startScale;
    private MonoBehaviour context;

    public Action onStopped;


    public void Play(MonoBehaviour context)
    {
        transform = context.transform;
        startScale = transform.localScale;
        this.context = context;

        animationRoutine = context.StartCoroutine(AnimationRoutine());
    }
    public void Stop(MonoBehaviour context)
    {
        if (animationRoutine == null) return;

        transform.localScale = startScale;
        transform = null;

        context.StopCoroutine(animationRoutine);
        animationRoutine = null;

        onStopped?.Invoke();
    }
    public void Stop()
    {
        if (context == null) return;
        Stop(context);
    }


    private IEnumerator AnimationRoutine()
    {
        OnStarted();

        Vector3 baseScale = transform.localScale;
        float timer = 0f;

        while (timer < duration)
        {
            float t = timer / duration;
            float scaleValue = curve.Evaluate(t); // например 1.0 → 1.2 → 1.0

            transform.localScale = baseScale * scaleValue;

            timer += Time.deltaTime;
            yield return null;
        }

        transform.localScale = baseScale; // финализируем

        Stop();
    }

    private void OnStarted()
    {
        earnParticle.Play();
    }


    private void LogWarning(object message) => Debug.LogWarning($"[ScaleAnimation] {message}");
}
