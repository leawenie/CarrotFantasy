using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract partial class View<TViewModel>
    where TViewModel : ViewModel
{
    protected GameObject FindObject(
        string path,
        bool includeInactive = true,
        string sceneName = null
    )
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("对象路径不能为空。", nameof(path));

        Scene scene =
            sceneName == null
                ? SceneManager.GetActiveScene()
                : SceneManager.GetSceneByName(sceneName);

        if (!scene.IsValid() || !scene.isLoaded)
        {
            Debug.Log($"scene={scene.name}, valid={scene.IsValid()}, loaded={scene.isLoaded}");
            throw new InvalidOperationException(
                $"场景 '{sceneName ?? "<活动场景>"}' 无效或未加载，无法查找 '{path}'。"
            );
        }

        string[] segments = path.Split('/');
        Transform current = null;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == segments[0])
            {
                current = root.transform;
                break;
            }
        }

        if (current == null)
        {
            throw new InvalidOperationException(
                $"场景 '{scene.name}' 中找不到根对象 '{segments[0]}'。路径：'{path}'。"
            );
        }

        for (int i = 1; i < segments.Length; i++)
        {
            Transform child = current.Find(segments[i]);

            if (child == null)
            {
                throw new InvalidOperationException(
                    $"场景 '{scene.name}' 中，'{current.name}' 下找不到子对象 "
                        + $"'{segments[i]}'。路径：'{path}'。"
                );
            }

            current = child;
        }

        GameObject target = current.gameObject;

        if (!includeInactive && !target.activeInHierarchy)
        {
            throw new InvalidOperationException(
                $"场景 '{scene.name}' 中的对象 '{path}' 在层级中未激活。"
            );
        }

        return target;
    }

    protected T FindObject<T>(string path, bool includeInactive = true, string sceneName = null)
        where T : Component
    {
        GameObject target = FindObject(path, includeInactive, sceneName);
        T component = target.GetComponent<T>();

        if (component == null)
        {
            throw new InvalidOperationException(
                $"场景 '{target.scene.name}' 中的对象 '{path}' "
                    + $"缺少组件 '{typeof(T).FullName}'。"
            );
        }

        return component;
    }

    protected GameObject FindObject(
        string path,
        Transform startRoot,
        bool includeInactive = true,
        string sceneName = null
    )
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("对象路径不能为空。", nameof(path));

        Scene scene =
            sceneName == null
                ? SceneManager.GetActiveScene()
                : SceneManager.GetSceneByName(sceneName);

        if (!scene.IsValid() || !scene.isLoaded)
        {
            Debug.Log($"scene={scene.name}, valid={scene.IsValid()}, loaded={scene.isLoaded}");
            throw new InvalidOperationException(
                $"场景 '{sceneName ?? "<活动场景>"}' 无效或未加载，无法查找 '{path}'。"
            );
        }

        string[] segments = path.Split('/');
        Transform current = null;

        foreach (Transform root in startRoot)
        {
            if (root.name == segments[0])
            {
                current = root.transform;
                break;
            }
        }

        if (current == null)
        {
            throw new InvalidOperationException(
                $"场景 '{scene.name}' 中找不到根对象 '{segments[0]}'。路径：'{path}'。"
            );
        }

        for (int i = 1; i < segments.Length; i++)
        {
            Transform child = current.Find(segments[i]);

            if (child == null)
            {
                throw new InvalidOperationException(
                    $"场景 '{scene.name}' 中，'{current.name}' 下找不到子对象 "
                        + $"'{segments[i]}'。路径：'{path}'。"
                );
            }

            current = child;
        }

        GameObject target = current.gameObject;

        if (!includeInactive && !target.activeInHierarchy)
        {
            throw new InvalidOperationException(
                $"场景 '{scene.name}' 中的对象 '{path}' 在层级中未激活。"
            );
        }

        return target;
    }

    protected T FindObject<T>(
        string path,
        Transform startRoot,
        bool includeInactive = true,
        string sceneName = null
    )
    {
        GameObject target = FindObject(path, startRoot, includeInactive, sceneName);
        T component = target.GetComponent<T>();

        if (component == null)
        {
            throw new InvalidOperationException(
                $"场景 '{target.scene.name}' 中的对象 '{path}' "
                    + $"缺少组件 '{typeof(T).FullName}'。"
            );
        }
        return component;
    }
}
