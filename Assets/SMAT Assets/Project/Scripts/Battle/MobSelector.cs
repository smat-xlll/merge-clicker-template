using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;


public class MobSelector : Page
{
    private const string loggerName = "MobSelector";

    [SerializeField] private ObjectPool mobUIPool;
    [SerializeField] private ObjectPool worldMobPool;

    [Header("Indicators")]
    [SerializeField] private Image[] indicators;
    [SerializeField] private Sprite filledIndicator, emptyIndicator;
    [SerializeField] private Color filledColor = Color.green, emptyColor = Color.gray;

    public Action onBattleCancel;

    private MobControl mobControl;
    private BattleRound battleRound;
    private List<Mob> selectedMobs = new List<Mob>();
    private AcceptPanel acceptPanel;

    public bool SelectingIsAvailable => worldMobPool.ActiveObjects.Count() >= 1;


    public void Init(MobControl mobControl, BattleRound battleRound, AcceptPanel acceptPanel)
    {
        this.mobControl = mobControl;
        this.battleRound = battleRound;
        this.acceptPanel = acceptPanel;
    }


    public void StartToSelect()
    {
        mobUIPool.ReturnAllToPool();
        selectedMobs.Clear();
        RefreshIndicators();

        foreach (var item in selectedMobs)
        {
            Log(item.name);
        }

        foreach (var mob in GetActiveMobs())
        {
            MobUI mobUI = mobUIPool.Get().GetComponent<MobUI>();

            mobUI.Init(mobControl, this);
            mobUI.Set(mob);
        }

        gameObject.SetActive(true);
    }
    public void ClickBy(Mob mob)
    {
        if (IsSelected(mob))
        {
            Unselect(mob);
            RefreshIndicators();
            return;
        }
        
        if (TrySelect(mob)) RefreshIndicators();
    }
    public bool IsSelected(Mob mob) => selectedMobs.Contains(mob);
    public void BattleCancel()
    {
        onBattleCancel?.Invoke();
        gameObject.SetActive(false);
    }

    private void ApplySelection()
    {
        // if (selectedMobs < indicators.Length) LogError()

        battleRound.Start(selectedMobs.ToArray(), mobControl, Game.Instance); // HACK: Game.Instance является контекстом для BattleRound
        acceptPanel.Close();
        gameObject.SetActive(false);
    }
    private bool TrySelect(Mob mob)
    {
        selectedMobs.Add(mob);
        Log($"{mob} {mob.Data.Id} selected");

        Log($"selected mobs count - {selectedMobs.Count}, worldMobPool.ActiveObjects count {worldMobPool.ActiveObjects.Count()}");

        if (selectedMobs.Count >= indicators.Length)
        {
            OnMaxSelected();
            ApplySelection();
        }
        else if (selectedMobs.Count >= worldMobPool.ActiveObjects.Count())
        {
            ApplySelection();
        }

        return true;
    }
    private void Unselect(Mob mob)
    {
        if (selectedMobs.Count <= 0)
        {
            LogError("Selected mobs count <= 0");
            return;
        }
        else if (!selectedMobs.Contains(mob))
        {
            LogError($"{mob} cant be unselected, because is not selected");
            return;
        }

        selectedMobs.Remove(mob);
        Log($"{mob} {mob.name} unselected");
    }
    private void RefreshIndicators()
    {
        for (int i = 0; i < indicators.Length; i++)
        {
            bool isFilled = i < selectedMobs.Count;
            indicators[i].sprite = isFilled ? filledIndicator : emptyIndicator;
            indicators[i].color = isFilled ? filledColor : emptyColor;
        }
    }
    private void OnMaxSelected()
    {
        Debug.Log("OnMaxSelected9)");
    }
    private List<Mob> GetActiveMobs()
    {
        var mobDataList = new List<Mob>();

        foreach (var obj in worldMobPool.ActiveObjects)
        {
            if (obj != null && obj.TryGetComponent<Mob>(out var mob))
            {
                mobDataList.Add(mob);
            }
        }

        return mobDataList;
    }

    private void LogError(object message) => Debug.LogError($"[{loggerName}] {message}");
    private void Log(object message) => Debug.Log($"[{loggerName}] {message}");
}
