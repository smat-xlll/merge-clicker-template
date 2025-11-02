using SMAT.PointsSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mob : MonoBehaviour
{
    [SerializeField] private float mergeRadius = 0.13f;
    [SerializeField] private ScaleAnimation clickAnimation;

    private SpriteRenderer spriteRenderer;
    private Vector3 offset;
    private bool isDragging = false;
    private Camera mainCamera;
    private string id = "";
    private MobData currentData;
    private MobControl mobControl;
    private EarnControl earnControl;
    private bool battleMode = false;
    private ObjectPool mobPool;

    public MobData Data => currentData;


    public void Init(MobControl mobControl, EarnControl earnControl, ObjectPool mobPool)
    {
        this.mobControl = mobControl;
        this.earnControl = earnControl;
        this.mobPool = mobPool;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        mainCamera = Camera.main;
    }


    public void SetData(MobData newData)
    {
        Log($"Data started change {currentData} to {newData}");
        currentData = newData;
        id = newData.Id;
        spriteRenderer.sprite = newData.Sprite;
    }


    private void OnMouseDrag()
    {
        if (battleMode) return;

        isDragging = true;
        Vector3 mouseWorldPos = GetMouseWorldPosition();
        transform.position = mouseWorldPos + offset;
    }
    private void OnMouseDown()
    {
        if (battleMode) return;

        Vector3 mouseWorldPos = GetMouseWorldPosition();
        offset = transform.position - mouseWorldPos;

        EarnByClick();
    }
    private void OnMouseUp()
    {
        if (battleMode) return;

        if (isDragging)
        {
            isDragging = false;
            TryMerge();
        }
    }


    private void EarnByClick()
    {
        StopAnimation();
        Animate();
        Earn();
    }
    private void StopAnimation()
    {
        clickAnimation.Stop(this);
    }
    private void Animate()
    {
        clickAnimation.Play(this);
    }
    private void Earn()
    {
        earnControl.ClickByMob(Data);
    }
    private bool TryMerge()
    {
        Collider2D[] attachedColliders = Physics2D.OverlapCircleAll(transform.position, mergeRadius);
        foreach (var collider in attachedColliders)
        {
            Mob attachedMob;
            if (!collider.TryGetComponent(out attachedMob)) continue;
            else if (attachedMob == this) continue;
            else if (attachedMob.id == this.id)
            {
                Merge(attachedMob);
                return true;
            }
            else continue;
        }
        // Log("Mob for merge not founded!");
        return false;
    }
    private void Merge(Mob mob)
    {
        MobData nextMobData = mobControl.GetNextMob(Data);
        if (nextMobData == null)
        {
            Log("Next mob data == null");
            return;
        }

        if (mobControl.MaxOpenedMob == Data)
        {
            mobControl.OpenNewMob(transform);
        }

        SetData(nextMobData);
        mobPool.ReturnToPool(mob.gameObject);
        Log($"Mob {this} and {mob} merged!");
    }
    private void ChangeModeToBattle()
    {
        battleMode = true;
    }
    private void ChangeModeToMerge()
    {
        battleMode = false;
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = Mathf.Abs(mainCamera.transform.position.z); // for 2D-camera
        return mainCamera.ScreenToWorldPoint(mouseScreenPos);
    }
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = UnityEngine.Color.blue;
        Gizmos.DrawWireSphere(transform.position, mergeRadius);
    }
#endif
    private void Log(object message) => Debug.Log($"[{this}] ---> {message}");
}
