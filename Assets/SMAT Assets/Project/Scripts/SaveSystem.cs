using SMAT.PointsSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveSystem
{
    [SerializeField] private ObjectPool mobPool;

    private MobControl mobControl;


    public void Init(MobControl mobControl)
    {
        this.mobControl = mobControl;
    }

    public void Save(GameProgress progress)
    {
        PlayerPrefs.SetInt("Coins", progress.coins.Amount);
        PlayerPrefs.SetInt("Diamonds", progress.diamonds.Amount);
        PlayerPrefs.SetInt("Cups", progress.cups.Amount);
        SaveMobs();
    }
    public void Load(GameProgress progress)
    {
        progress.coins.Set(PlayerPrefs.GetInt("Coins"));
        progress.diamonds.Set(PlayerPrefs.GetInt("Diamonds"));
        progress.cups.Set(PlayerPrefs.GetInt("Cups"));
        LoadMobs();
    }



    private void SaveMobs()
    {
        IEnumerable<GameObject> mobs = mobPool.ActiveObjects;

        MobsInfoContainer container = new MobsInfoContainer();
        foreach (var m in mobs)
        {
            if (m.TryGetComponent(out Mob mob))
            {
                MobSaveInfo info = new MobSaveInfo();
                info.id = mob.Data.Id;
                info.posX = m.transform.position.x;
                info.posY = m.transform.position.y;
                container.mobs.Add(info);
            }
        }

        string json = JsonUtility.ToJson(container);
        PlayerPrefs.SetString("Mobs", json);
        PlayerPrefs.Save();
    }
    private void LoadMobs()
    {
        if (!PlayerPrefs.HasKey("SavedMobs"))
            return;

        string json = PlayerPrefs.GetString("Mobs");
        var container = JsonUtility.FromJson<MobsInfoContainer>(json);

        foreach (var info in container.mobs)
        {
            var pos = new Vector2(info.posX, info.posY);
            Mob mob = mobControl.Spawn(info.id, pos);
        }
    }
}


[Serializable]
public class MobSaveInfo
{
    public string id;
    public float posX, posY;
}

[Serializable]
public class MobsInfoContainer
{
    public List<MobSaveInfo> mobs = new List<MobSaveInfo>();
}
