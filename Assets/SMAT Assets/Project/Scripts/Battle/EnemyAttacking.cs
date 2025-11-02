using System;
using System.Collections;
using TMPro;
using UnityEngine;

[Serializable]
public class EnemyAttacking
{
    [SerializeField] private AcceptPanel acceptPanel;
    [SerializeField] private TextMeshProUGUI acceptString;
    [SerializeField] private TextMeshProUGUI remainingTextUI;
    [SerializeField] private TextMeshProUGUI remainingString;
    [Tooltip("In seconds")]
    [SerializeField] private float interval = 60.0f;

    private Coroutine attackWaiting;
    private MonoBehaviour context;
    private MobSelector mobSelector;
    private MobControl mobControl;


    public void Init(MonoBehaviour context, MobSelector mobSelector, MobControl mobControl)
    {
        if (this.context != null)
        {
            LogError("Already inited!");
            return;
        }

        this.mobControl = mobControl;
        this.mobSelector = mobSelector;
        this.context = context;

        //mobSelector.onBattleCancel += StartWaiting;

        StartWaiting(); // TODO: начинать ждать только когда игрок купит первого моба
    }
    public void Uninit()
    {
        //mobSelector.onBattleCancel -= StartWaiting;
    }
    


    public void StartWaiting()
    {
        StopWaiting();
        attackWaiting = context.StartCoroutine(AttackWaiting());
    }
    private void StopWaiting()
    {
        if (attackWaiting != null) context.StopCoroutine(attackWaiting);
    }
    private IEnumerator AttackWaiting()
    {
        yield return new WaitUntil(() => mobControl.IsHasMob);

        SetTextActive(true);

        float seconds = interval;
        while (seconds > 0)
        {
            RefreshRemainingText(seconds);

            yield return new WaitForSeconds(1);
            seconds--;
        }

        RefreshRemainingText(seconds);

        if (mobSelector.SelectingIsAvailable)
            acceptPanel.Ask(AcceptBattle, CancelBattle, acceptString.text);
        else StartWaiting();
    }
    private void RefreshRemainingText(float seconds)
    {
        remainingTextUI.text = remainingString.text + " " + seconds.ToString();
    }
    private void SetTextActive(bool active)
    {
        remainingTextUI.gameObject.SetActive(active);
    }
    private void AcceptBattle()
    {
        mobSelector.StartToSelect();
    }
    private void CancelBattle()
    {
        StopWaiting();
        StartWaiting();
    }


    private void LogError(object message) => UnityEngine.Debug.LogError($"[EnemyAttacking] {message}");
}
