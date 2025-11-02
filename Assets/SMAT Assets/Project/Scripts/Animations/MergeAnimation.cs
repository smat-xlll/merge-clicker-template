using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MergeAnimation : Page
{
    [SerializeField] private ClickPanel continuePanel;
    [SerializeField] private GameObject mergeEffect;
    [SerializeField] private Image first, second, result;
    [SerializeField] private TextMeshProUGUI nameUI;
    [SerializeField] private TextMeshProUGUI namePrefixString;
    [Header("Settings")]
    [SerializeField] private Vector3 centerPos;
    [SerializeField] private float distanceX = 5f;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private AnimationCurve curve;
    
    private Coroutine animatingRoutine;



    private void OnEnable()
    {
        continuePanel.onClicked += Disable;
    }
    private void OnDestroy()
    {
        continuePanel.onClicked -= Disable;
    }

    public void Play(Sprite mergedMob, Sprite result, string mobName, Action onEnd = null)
    {
        this.first.sprite = mergedMob;
        this.second.sprite = mergedMob;
        this.result.sprite = result;

        nameUI.text = namePrefixString.text + " " + mobName;
        nameUI.gameObject.SetActive(false);
  
        this.first.gameObject.SetActive(true);
        this.second.gameObject.SetActive(true);
        this.result.gameObject.SetActive(false);
        mergeEffect.SetActive(false);

        gameObject.SetActive(true);

        MoveAnimationUI animationFirst = new MoveAnimationUI();
        MoveAnimationUI animationSecond = new MoveAnimationUI();

        Vector3 startPosFirst = centerPos;
        startPosFirst.x += distanceX;
        this.first.rectTransform.anchoredPosition = startPosFirst;

        Vector3 startPosSecond = centerPos;
        startPosSecond.x -= distanceX;
        this.second.rectTransform.anchoredPosition = startPosSecond;

        animationFirst.Play(centerPos, this.first.rectTransform, this, curve, duration, onEnd);
        animationSecond.Play(centerPos, this.second.rectTransform, this, curve, duration, Merge);

    
    }

    private void Merge()
    {
        first.gameObject.SetActive(false);
        second.gameObject.SetActive(false);
        result.gameObject.SetActive(true);

        nameUI.gameObject.SetActive(true);
        mergeEffect.SetActive(true);
        continuePanel.SetActive(true);
    }
    private void Disable()
    {
        continuePanel.SetActive(false);
        gameObject.SetActive(false);
    }
}
