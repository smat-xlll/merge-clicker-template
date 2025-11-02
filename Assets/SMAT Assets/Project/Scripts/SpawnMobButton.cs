using SMAT.ShopModule;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SpawnMobButton : MonoBehaviour
{
    [SerializeField] private Image mobImage;
    [SerializeField] private SpawnButtonType spawnType;

    private MobControl mobControl;
    private Button button;

    public void Init(MobControl mobControl)
    {
        this.mobControl = mobControl;
        button = GetComponent<Button>();

        RefreshMobImage();

        button.onClick.RemoveAllListeners(); // на всякий случай очищаем старые
        button.onClick.AddListener(OnClick);

        mobControl.onNewMobOpened += RefreshMobImage;
    }

    private void Uninit()
    {
        if (button != null)
            button.onClick.RemoveListener(OnClick);
    }

    private void OnDestroy()
    {
        Uninit();
    }
    private void OnEnable()
    {
        if (mobControl != null)
            RefreshMobImage();
    }

    private void OnClick()
    {
        switch (spawnType)
        {
            case SpawnButtonType.Buy:
                mobControl.TryBuyMob();
                break;
            case SpawnButtonType.MaxOpened:
                mobControl.SpawnMaxOpenedMob();
                break;
        }
    }

    private void RefreshMobImage()
    {
        MobData mob = null;

        switch (spawnType)
        {
            case SpawnButtonType.Buy:
                mob = mobControl.MobForBuy;
                break;
            case SpawnButtonType.MaxOpened:
                mob = mobControl.MaxOpenedMob;
                break;
        }

        if (mob == null)
        {
            Log("MobData == null for spawnType: " + spawnType);
            return;
        }

        mobImage.sprite = mob.Sprite;
    }

    private void Log(object message)
    {
        Debug.Log($"[BuyMobButton] {message}");
    }
    private void LogError(object message)
    {
        Debug.LogError($"[BuyMobButton] {message}");
    }

    public enum SpawnButtonType
    {
        Buy,
        MaxOpened
    }
}
