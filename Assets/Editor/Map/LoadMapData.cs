using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GridRoot))]
public class LoadMapData : Editor
{
    private int levelId;

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (!Application.isPlaying)
        {
            return;
        }
        levelId = EditorGUILayout.IntField("关卡 Id", levelId);

        var root = (GridRoot)target;
        Transform gridsRoot = root.transform;
        if (gridsRoot == null)
            return;

        var grids = gridsRoot
            .GetComponentsInChildren<GridItem>(true)
            .OrderBy(item => item.GridIndex)
            .ToArray();

        if (GUILayout.Button("加载关卡数据"))
        {
            cfg.LevelConfig config = GameConfig.Tables.TbLevel.Get(levelId);
            if (config == null)
                return;

            foreach (GridItem item in grids)
            {
                cfg.GridMark mark = config.LevelMapEditorData.GridsMarkMap[item.GridIndex];
                switch (mark)
                {
                    case cfg.GridMark.Buildalbe:
                        item.EditorBuildMark = GridItem.BuildMark.Buildalbe;
                        break;
                    case cfg.GridMark.ObstacleSet:
                        item.EditorBuildMark = GridItem.BuildMark.ObstacleSet;
                        break;
                    case cfg.GridMark.RoadPoint:
                        item.EditorBuildMark = GridItem.BuildMark.RoadPoint;
                        break;
                    case cfg.GridMark.Unbuildable:
                        item.EditorBuildMark = GridItem.BuildMark.Unbuildable;
                        break;
                    default:
                        break;
                }

                foreach (Transform transform in item.gameObject.transform.Find("BuildModeRender"))
                {
                    transform.gameObject.SetActive(
                        transform.gameObject.name == item.EditorBuildMark.ToString()
                    );
                }
            }
        }
    }
}
