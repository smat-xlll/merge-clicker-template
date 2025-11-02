using SMAT.PointsSystem;
using System;
using UnityEngine;


[Serializable]
public class MobAttackLogic  
{
    private ObjectPool bulletPool;


    public void Init(ObjectPool bulletPool) 
    {
        this.bulletPool = bulletPool;
    }

    public void Attack(BattleMob attackedMob, int damage, Vector3 startPos)
    {
        if (bulletPool.Get().TryGetComponent(out Bullet bullet))
        {
            bullet.Init(bulletPool); // HACK: Инициализация происходит каждый раз когда происходит атака
            bullet.SetDamage(damage);
            bullet.Shoot(attackedMob.transform.position, attackedMob.Health, startPos);
        }
    }
}