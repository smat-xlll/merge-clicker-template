using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class MoveAnimation
{
    [SerializeField] private AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private float duration = 1.0f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private MonoBehaviour context;
    private Action onEnd;

    // Инициализация с позицией и колбеком завершения
    public void Play(Vector3 targetPosition, Transform obj, MonoBehaviour context, AnimationCurve curve, float duration, Action onEnd = null)
    {
        this.context = context;
        this.onEnd = onEnd;
        this.curve = curve;
        this.duration = duration;
        startPos = obj.position;
        targetPos = targetPosition;

        context.StartCoroutine(AnimationCoroutine());
    }
    public void Play(Vector3 targetPosition, Transform obj, MonoBehaviour context, Action onEnd = null)
    {
        this.context = context;
        this.onEnd = onEnd;
        startPos = obj.position;
        targetPos = targetPosition;

        context.StartCoroutine(AnimationCoroutine());
    }

    private IEnumerator AnimationCoroutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float curvedT = curve.Evaluate(t);
            context.transform.position = Vector3.Lerp(startPos, targetPos, curvedT);

            yield return null;
        }

        context.transform.position = targetPos; // точно на месте цели
        OnEnd();
    }

    private void OnEnd()
    {
        onEnd?.Invoke();
    }
}
