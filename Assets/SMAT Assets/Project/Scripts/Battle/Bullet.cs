using SMAT.PointsSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private MoveAnimation moveAnimation;

    private ObjectPool pool;
    private Points attackedHealth;
    private int damage = 1;


    public void Init(ObjectPool pool)
    {
        this.pool = pool;
    }
    public void Shoot(Vector2 targetPos, Points health, Vector3 startPos)
    {
        transform.position = startPos;
        moveAnimation.Play(targetPos, transform, this, Death);
        attackedHealth = health;
    }
    public void SetDamage(int damage) => this.damage = damage;

    private void Death()
    {
        attackedHealth.TrySubtract(damage);
        pool.ReturnToPool(gameObject);
    }
}
