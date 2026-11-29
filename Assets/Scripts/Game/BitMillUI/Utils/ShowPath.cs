using UnityEditor;
using UnityEngine;

public static class ShowPath
{
    [MenuItem("GameObject/复制层级路径", false, 10)]
    private static void CopyHierarchyPath(MenuCommand command)
    {
        GameObject selected = command.context as GameObject ?? Selection.activeGameObject;

        if (selected == null || !selected.scene.IsValid())
            return;

        string path = selected.name;

        for (Transform parent = selected.transform.parent; parent != null; parent = parent.parent)
        {
            path = parent.name + "/" + path;
        }

        GUIUtility.systemCopyBuffer = path;
        Debug.Log($"已复制路径：{path}", selected);
    }
}
