using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class MoveAnimationUI
{
    [SerializeField] private AnimationCurve curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private float duration = 1.0f;

    private Vector3 startPos;
    private Vector3 targetPos;
    private MonoBehaviour context;
    private Action onEnd;
    private RectTransform rectTransform;

    // Инициализация с позицией и колбеком завершения
    public void Play(Vector3 targetPosition, RectTransform rectTransform, MonoBehaviour context, AnimationCurve curve, float duration, Action onEnd = null)
    {
        this.context = context;
        this.onEnd = onEnd;
        this.curve = curve;
        this.duration = duration;
        this.rectTransform = rectTransform;
        startPos = rectTransform.anchoredPosition;
        targetPos = targetPosition;

        context.StartCoroutine(AnimationCoroutine());
    }
    public void Play(Vector3 targetPosition, RectTransform rectTransform, MonoBehaviour context, Action onEnd = null)
    {
        this.context = context;
        this.onEnd = onEnd;
        this.rectTransform = rectTransform;
        startPos = rectTransform.anchoredPosition;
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
            rectTransform.anchoredPosition = Vector3.Lerp(startPos, targetPos, curvedT);

            yield return null;
        }

        rectTransform.anchoredPosition = targetPos; // точно на месте цели
        OnEnd();
    }

    private void OnEnd()
    {
        onEnd?.Invoke();
    }
}
