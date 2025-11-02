using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int initialSize = 13;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();
    private readonly HashSet<GameObject> activeObjects = new HashSet<GameObject>();

    public IEnumerable<GameObject> ActiveObjects => activeObjects;

    public void Init()
    {
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject Get()
    {
        GameObject obj = pool.Count > 0 ? pool.Dequeue() : Instantiate(prefab, transform);
        obj.SetActive(true);
        activeObjects.Add(obj);
        return obj;
    }

    public void ReturnToPool(GameObject obj)
    {
        if (activeObjects.Remove(obj))
        {
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public void ReturnAllToPool()
    {
        foreach (var obj in new List<GameObject>(activeObjects))
        {
            ReturnToPool(obj);
        }
    }
}
