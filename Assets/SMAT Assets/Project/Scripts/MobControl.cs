using SMAT.PointsSystem;
using SMAT.ShopModule;
using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class MobControl
{
    private const string mobsPath = "Mobs";

    [SerializeField] private SpawnMobButton buyMobButton, adMobButton;
    [SerializeField] private ObjectPool mergeMobPool, battleMobPool;
    [SerializeField] private int price;
    [SerializeField] private int mergesToIncreaseBuyIndex = 6;
    [SerializeField] private Vector3 screenPlacerOffset;
    [SerializeField] private ScreenPlacer screenPlacer;
    [SerializeField] private MergeAnimation mergeAnimationUI;
    [SerializeField] private GameObject worldMergeEffect;

    private string currency = "coins";
    private PurchaseService purchaseService;
    private EarnControl earnControl;
    private MobData[] mobs;
    private int maxOpenedIndex = 0;
    private int mobForBuyIndex = 0;
    private Camera mainCam;

    public MobData MaxOpenedMob => mobs != null && mobs.Length > 0 && maxOpenedIndex < mobs.Length ? mobs[maxOpenedIndex] : null;
    public MobData MobForBuy => mobs != null && mobs.Length > 0 ? mobs[mobForBuyIndex] : null;
    public MobData GetNextMob(MobData data)
    {
        int index = Array.IndexOf(mobs, data);

        if (mobs == null) return null;
        else if (mobs.Length <= 0) return null;
        else if (index + 1 >= mobs.Length) return null;

        return mobs[index + 1];
    }
    public bool IsHasMob => mergeMobPool.ActiveObjects.Count() > 0;

    public Action onNewMobOpened;


    public void Init(ShopBootstrap shopBootstrap, EarnControl earnControl)
    {
        purchaseService = shopBootstrap.PurchaseService;

        var loaded = Resources.LoadAll<MobData>(mobsPath);
        mobs = loaded
            .OrderBy(mob =>
            {
                var parts = mob.name.Split('_');
                return int.TryParse(parts[0], out var n) ? n : int.MaxValue;
            }).ToArray();

        adMobButton.Init(this);
        buyMobButton.Init(this);

        mergeMobPool.Init();

        mainCam = Camera.main;

        this.earnControl = earnControl;
    }
    public void Uninit()
    {
    }


    public int GetLevel(MobData data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (mobs is null) throw new ArgumentNullException(nameof(mobs));

        return Array.IndexOf(mobs, data);
    }
    public void OpenNewMob(Transform mergedMob)
    {
        maxOpenedIndex++;
        if (maxOpenedIndex - mobForBuyIndex >= mergesToIncreaseBuyIndex) mobForBuyIndex++;

        Sprite mergedMobSprite = mobs[maxOpenedIndex - 1].Sprite;
        MobData newMob = mobs[maxOpenedIndex];

        worldMergeEffect.SetActive(true);
        worldMergeEffect.transform.position = mergedMob.position;

        mergeAnimationUI.Play(mergedMobSprite, newMob.Sprite, newMob.Name, DisableWorldMergeEffect);

        onNewMobOpened?.Invoke();
        Log($"New mob opened - {maxOpenedIndex} index");
    }
    public Mob Spawn(MobData data)
    {
        Mob mob = mergeMobPool.Get().GetComponent<Mob>();
        PlaceInView(mob.transform);  
        mob.Init(this, earnControl, mergeMobPool);
        mob.SetData(data);

        return mob;
    }
    public Mob Spawn(MobData data, Vector2 pos)
    {
        Mob mob = mergeMobPool.Get().GetComponent<Mob>();
        mob.transform.position = pos;
        mob.Init(this, earnControl, mergeMobPool);
        mob.SetData(data);

        return mob;
    }
    public Mob Spawn(string id, Vector2 pos)
    {
        foreach (var m in mobs)
        {
            if (m.Id == id)
            {
                return Spawn(m, pos);
            }
        }
        LogError("Mob not founded! Returned null");
        return null;
    }
    public bool TryBuyMob() // TODO: Настроить цены на мобов
    {
        bool priceIsSubtracted = purchaseService.TryPurchase(currency, price);
        if (priceIsSubtracted) Spawn(mobs[mobForBuyIndex]);

        return priceIsSubtracted;
    }
    public void SpawnMaxOpenedMob()
    {
        Spawn(mobs[maxOpenedIndex]);
    }
    public MobData GetDataByLevel(int level)
    {
        foreach (var m in mobs)
        {
            if (GetLevel(m) == level) return m;
        }

        LogWarning($"Mob with {level} level not founded");
        return null;
    }

    private void DisableWorldMergeEffect()
    {
        worldMergeEffect.SetActive(false);
    }
    private void PlaceInView(Transform objTransform) => screenPlacer.PlaceRandom(objTransform);

    private void Log(object message) => Debug.Log($"[MobControl] {message}");
    private void LogWarning(object message) => Debug.LogWarning($"[MobControl] {message}");
    private void LogError(object message) => Debug.LogError($"[MobControl] {message}");
}
