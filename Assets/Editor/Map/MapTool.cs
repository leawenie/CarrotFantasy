using System.Linq;
using log4net.Core;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GridItem))]
public class MapTool : Editor
{
    private int obstacleIdInput;
    private int levelId = 1001;
    private static readonly System.Collections.Generic.List<int> roadPointOrder = new();

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (!Application.isPlaying)
        {
            return;
        }

        var grid = (GridItem)target;
        EditorGUILayout.LabelField("格子索引", grid.GridIndex.ToString());
        if (GUILayout.Button("设为可建造"))
        {
            grid.EditorBuildMark = GridItem.BuildMark.Buildalbe;
            foreach (Transform transform in grid.gameObject.transform.Find("BuildModeRender"))
            {
                transform.gameObject.SetActive(
                    transform.gameObject.name == GridItem.BuildMark.Buildalbe.ToString()
                );
            }
        }
        if (GUILayout.Button("设为不可建造"))
        {
            grid.EditorBuildMark = GridItem.BuildMark.Unbuildable;
            foreach (Transform transform in grid.gameObject.transform.Find("BuildModeRender"))
            {
                transform.gameObject.SetActive(
                    transform.gameObject.name == GridItem.BuildMark.Unbuildable.ToString()
                );
            }
        }
        if (GUILayout.Button("设为路径点"))
        {
            if (!roadPointOrder.Contains(grid.GridIndex))
                roadPointOrder.Add(grid.GridIndex);
            grid.EditorBuildMark = GridItem.BuildMark.RoadPoint;
            foreach (Transform transform in grid.gameObject.transform.Find("BuildModeRender"))
            {
                transform.gameObject.SetActive(
                    transform.gameObject.name == GridItem.BuildMark.RoadPoint.ToString()
                );
            }
        }

        obstacleIdInput = EditorGUILayout.IntField("障碍物 Id", obstacleIdInput);
        levelId = EditorGUILayout.IntField("关卡 Id", levelId);

        if (GUILayout.Button("设为障碍物占位"))
        {
            cfg.ObstacleConfig config = GameConfig.Tables.TbObstacle.Get(obstacleIdInput);
            cfg.LevelConfig configLevel = GameConfig.Tables.TbLevel.Get(levelId);
            if (config == null)
            {
                Debug.Log("不存在这个障碍物");
                return;
            }
            if (configLevel == null)
            {
                Debug.Log("不存在这个关卡");
                return;
            }
            grid.EditorObstacleId = obstacleIdInput;
            grid.EditorBuildMark = GridItem.BuildMark.ObstacleSet;
            foreach (Transform transform in grid.gameObject.transform.Find("BuildModeRender"))
            {
                transform.gameObject.SetActive(
                    transform.gameObject.name == GridItem.BuildMark.ObstacleSet.ToString()
                );
            }
            int colCount = configLevel.LevelMapEditorData.GridColums;
            int rowCount = configLevel.LevelMapEditorData.GridRows;
            if (grid.transform.parent == null)
                return;

            var gridList = grid
                .transform.parent.GetComponentsInChildren<GridItem>(true)
                .OrderBy(item => item.GridIndex)
                .ToArray();

            foreach (cfg.GridOffset offset in config.ObstacleAffctGridsOffset)
            {
                int row = grid.GridIndex / colCount;
                int col = grid.GridIndex % colCount;

                int targetRow = row - offset.Y;
                int targetCol = col + offset.X;

                if (
                    targetRow < 0
                    || targetRow >= rowCount
                    || targetCol < 0
                    || targetCol >= colCount
                )
                {
                    continue;
                }
                int targetGridIndex = grid.GridIndex + (colCount * -offset.Y) + offset.X;
                gridList[targetGridIndex].EditorBuildMark = GridItem.BuildMark.Affected;
                foreach (
                    Transform transform in gridList[targetGridIndex]
                        .gameObject.transform.Find("BuildModeRender")
                )
                {
                    transform.gameObject.SetActive(
                        transform.gameObject.name == GridItem.BuildMark.Affected.ToString()
                    );
                }
            }
        }

        EditorGUILayout.LabelField("建造标记", grid.EditorBuildMark.ToString());
        EditorGUILayout.LabelField("当前障碍物", grid.EditorObstacleId?.ToString() ?? "无");

        if (grid.EditorObstacleId.HasValue && GUILayout.Button("清除障碍物"))
            grid.EditorObstacleId = null;

        Transform gridsRoot = grid.transform.parent;
        if (gridsRoot == null)
            return;

        var grids = gridsRoot
            .GetComponentsInChildren<GridItem>(true)
            .OrderBy(item => item.GridIndex)
            .ToArray();

        EditorGUILayout.Space();

        DrawExport(
            "可建造",
            string.Join(
                ",",
                grids
                    .Where(item => item.EditorBuildMark == GridItem.BuildMark.Buildalbe)
                    .Select(item => item.GridIndex)
            )
        );

        DrawExport(
            "不可建造",
            string.Join(
                ",",
                grids
                    .Where(item => item.EditorBuildMark == GridItem.BuildMark.Unbuildable)
                    .Select(item => item.GridIndex)
            )
        );

        DrawExport(
            "障碍物",
            string.Join(
                ";",
                grids
                    .Where(item =>
                        item.EditorObstacleId.HasValue
                        && item.EditorBuildMark == GridItem.BuildMark.ObstacleSet
                    )
                    .Select(item => $"{item.GridIndex},{item.EditorObstacleId.Value}")
            )
        );

        DrawExport("路径点", string.Join(";", roadPointOrder));

        DrawExport(
            "GridsMarkMap",
            string.Join(
                ";",
                grids.Select(item => $"{item.GridIndex},{item.EditorBuildMark.ToString()}")
            )
        );
    }

    private static void DrawExport(string label, string value)
    {
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        EditorGUILayout.SelectableLabel(value, EditorStyles.textField, GUILayout.Height(18));

        if (GUILayout.Button($"复制{label}"))
            EditorGUIUtility.systemCopyBuffer = value;
    }
}
