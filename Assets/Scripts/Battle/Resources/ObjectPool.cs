using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    //预制体和对象池字典
    private System.Collections.Generic.Dictionary<
        GameObject,
        System.Collections.Generic.Stack<GameObject>
    > pools = new();

    //租借出去的对象
    private System.Collections.Generic.HashSet<GameObject> rents = new();

    //游戏物体和预制体的字典
    private System.Collections.Generic.Dictionary<GameObject, GameObject> sources = new();

    private Transform root; //对象池根目录
    private const int prePoolMaxCount = 100;

    public ObjectPool(Transform owner)
    {
        if (!owner)
            throw new System.ArgumentNullException(nameof(owner));

        GameObject objectPool = new GameObject("ObjectPool");
        objectPool.transform.SetParent(owner);
        root = objectPool.transform;
        root.gameObject.SetActive(false);
    }

    public GameObject Get(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out System.Collections.Generic.Stack<GameObject> stack))
        {
            stack = new();
            pools.Add(prefab, stack);
        }

        GameObject canditate = null;

        while (canditate == null && stack.Count > 0)
            canditate = stack.Pop();

        if (canditate == null)
        {
            GameObject instance = GameObject.Instantiate(prefab, root);
            instance.SetActive(false);
            canditate = instance;
        }

        sources.Add(canditate, prefab);
        rents.Add(canditate);
        return canditate;
    }

    public void Release(GameObject instance)
    {
        if (!sources.TryGetValue(instance, out GameObject prefab))
            return;
        if (!rents.Contains(instance))
            return;

        sources.Remove(instance);
        rents.Remove(instance);

        instance.SetActive(false);
        instance.transform.SetParent(root);

        System.Collections.Generic.Stack<GameObject> pool = pools[prefab];
        if (pool.Count < prePoolMaxCount)
            pool.Push(instance);
        else
            Object.Destroy(instance);
    }

    public void Clear()
    {
        foreach (System.Collections.Generic.Stack<GameObject> stack in pools.Values)
        {
            foreach (GameObject instance in stack)
            {
                if (instance != null)
                    Object.Destroy(instance);
            }
        }

        foreach (GameObject instance in sources.Keys)
        {
            if (instance != null)
                Object.Destroy(instance);
        }

        pools.Clear();
        sources.Clear();
        rents.Clear();
    }
}
