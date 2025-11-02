using System;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class ScreenPlacer  
{
    [SerializeField] private float top = 13f;
    [SerializeField] private float bottom = 26f;
    [SerializeField] private float left = 13f;
    [SerializeField] private float right = 26f;

    // Случайная позиция на экране (учитывая отступы)
    public void PlaceRandom(Transform obj)
    {
        var cam = Camera.main;
        // Рассчитываем границы с учетом отступов
        var min = cam.ViewportToWorldPoint(new Vector3(0 + left, 0 + bottom, cam.nearClipPlane));
        var max = cam.ViewportToWorldPoint(new Vector3(1 - right, 1 - top, cam.nearClipPlane));
        float x = Random.Range(min.x, max.x);
        float y = Random.Range(min.y, max.y);
        obj.position = new Vector3(x, y, 0);
    }

    // Случайная позиция слева до центра (учитывая отступы)
    public void PlaceLeft(Transform obj)
    {
        var cam = Camera.main;
        var min = cam.ViewportToWorldPoint(new Vector3(0 + left, 0 + bottom, cam.nearClipPlane));
        var center = cam.ViewportToWorldPoint(new Vector3(0.5f, 1 - top, cam.nearClipPlane));
        float x = Random.Range(min.x, center.x);
        float y = Random.Range(min.y, center.y);
        obj.position = new Vector3(x, y, 0);
    }

    // Случайная позиция справа до центра (учитывая отступы)
    public void PlaceRight(Transform obj)
    {
        var cam = Camera.main;
        var center = cam.ViewportToWorldPoint(new Vector3(0.5f, 0 + bottom, cam.nearClipPlane));
        var max = cam.ViewportToWorldPoint(new Vector3(1 - right, 1 - top, cam.nearClipPlane));
        float x = Random.Range(center.x, max.x);
        float y = Random.Range(center.y, max.y);
        obj.position = new Vector3(x, y, 0);
    }

    // Центр слева (учитывая отступы)
    public void PlaceLeftCenter(Transform obj)
    {
        var cam = Camera.main;
        var pos = cam.ViewportToWorldPoint(new Vector3(0 + left, 0.5f, cam.nearClipPlane));
        obj.position = new Vector3(pos.x, pos.y, 0);
    }

    // Центр справа (учитывая отступы)
    public void PlaceRightCenter(Transform obj)
    {
        var cam = Camera.main;
        var pos = cam.ViewportToWorldPoint(new Vector3(1 - right, 0.5f, cam.nearClipPlane));
        obj.position = new Vector3(pos.x, pos.y, 0);
    }
}
