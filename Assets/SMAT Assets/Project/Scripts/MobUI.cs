using Assets.SMAT_Assets;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class MobUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameTextUI;
    [SerializeField] private TextMeshProUGUI levelTextUI;
    [SerializeField] private Button button;
    [SerializeField] private GameObject selectedIcon;

    private MobControl mobControl;
    private MobSelector mobSelector;
    private Mob mob;

    public Mob WorldMob => mob;


    public void Init(MobControl mobControl, MobSelector mobSelector)
    {
        if (mobControl is null) throw new ArgumentNullException(nameof(mobControl));

        this.mobControl = mobControl;
        this.mobSelector = mobSelector;

        Subscribe();
    }
    private void OnDestroy()
    {
        Unsubscribe();
    }
    private void Subscribe()
    {
        button.onClick.AddListener(OnClick);
    }
    private void OnEnable()
    {
        selectedIcon.SetActive(false);
    }


    private void Unsubscribe()
    {
        button.onClick.RemoveListener(OnClick);
    }


    public void Set(Mob mob)
    {
        if (mob is null) throw new ArgumentNullException(nameof(mob));
        MobData data = mob.Data;
        this.mob = mob;

        if (nameTextUI is null) throw new ArgumentNullException(nameof(nameTextUI));
        if (icon is null) throw new ArgumentNullException(nameof(icon));
        if (levelTextUI is null) throw new ArgumentNullException(nameof(levelTextUI));

        nameTextUI.text = data.Name;
        icon.sprite = data.Sprite;

        int level = mobControl.GetLevel(data);
        levelTextUI.text = level.ToString();
    }
    

    private void OnClick()
    {
        mobSelector.ClickBy(WorldMob);
        if (mobSelector.IsSelected(mob)) SetAsSelected();
        else SetAsUnselected();
    }
    private void SetAsSelected()
    {
        selectedIcon.SetActive(true);
    }
    private void SetAsUnselected()
    {
        selectedIcon.SetActive(false);
    }


    private void LogError(object message) => Debug.LogError(message);
}
