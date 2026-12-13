using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GridItem))]
public class MapTool : Editor
{
    private int obstacleIdInput;
    private int levelId = 1001;
    private static readonly List<GridItem> roadPointOrder = new();

    [InitializeOnEnterPlayMode]
    private static void ResetRoadOrder(EnterPlayModeOptions options)
    {
        roadPointOrder.Clear();
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (!Application.isPlaying)
            return;

        var grid = (GridItem)target;
        Transform root = grid.transform.parent;
        if (root == null)
            return;

        var grids = root.GetComponentsInChildren<GridItem>(true)
            .OrderBy(item => item.GridIndex)
            .ToArray();

        EditorGUILayout.LabelField("格子索引", grid.GridIndex.ToString());
        levelId = EditorGUILayout.IntField("关卡 Id", levelId);

        if (GUILayout.Button("设为可建造"))
            ChangeMark(grid, GridItem.BuildMark.Buildalbe, grids);
        if (GUILayout.Button("设为不可建造"))
            ChangeMark(grid, GridItem.BuildMark.Unbuildable, grids);
        if (GUILayout.Button("设为路径点"))
            ChangeMark(grid, GridItem.BuildMark.RoadPoint, grids);
        if (GUILayout.Button("重置格子状态"))
            ChangeMark(grid, default, grids);

        obstacleIdInput = EditorGUILayout.IntField("障碍物 Id", obstacleIdInput);
        if (GUILayout.Button("设为障碍物占位"))
            SetObstacle(grid, grids);

        EditorGUILayout.LabelField("建造标记", grid.EditorBuildMark.ToString());
        EditorGUILayout.LabelField("当前障碍物", grid.EditorObstacleId?.ToString() ?? "无");
        if (grid.EditorObstacleId.HasValue && GUILayout.Button("清除障碍物"))
            ChangeMark(grid, default, grids);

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
                        item.EditorBuildMark == GridItem.BuildMark.ObstacleSet
                        && item.EditorObstacleId.HasValue
                    )
                    .Select(item => $"{item.GridIndex},{item.EditorObstacleId.Value}")
            )
        );
        DrawExport(
            "路径点",
            string.Join(
                ";",
                roadPointOrder
                    .Where(item =>
                        item != null
                        && item.transform.parent == root
                        && item.EditorBuildMark == GridItem.BuildMark.RoadPoint
                    )
                    .Select(item => item.GridIndex)
            )
        );
        DrawExport(
            "GridsMarkMap",
            string.Join(";", grids.Select(item => $"{item.GridIndex},{item.EditorBuildMark}"))
        );
    }

    private void ChangeMark(GridItem grid, GridItem.BuildMark mark, GridItem[] grids)
    {
        if (!TryGetLevel(out var level))
            return;

        if (mark == GridItem.BuildMark.RoadPoint)
        {
            if (!roadPointOrder.Contains(grid))
                roadPointOrder.Add(grid);
        }
        else
        {
            roadPointOrder.Remove(grid);
        }

        grid.EditorObstacleId = null;
        grid.EditorBuildMark = mark;
        RefreshCoverage(grids, level);
    }

    private void SetObstacle(GridItem grid, GridItem[] grids)
    {
        if (!TryGetLevel(out var level))
            return;

        if (!GameConfig.Tables.TbObstacle.DataMap.TryGetValue(obstacleIdInput, out var obstacle))
        {
            Debug.LogWarning($"找不到障碍物配置 {obstacleIdInput}", grid);
            return;
        }

        var preview = grid.transform.Find("BuildModeRender/ObstacleSet");
        if (preview == null || !preview.TryGetComponent(out SpriteRenderer renderer))
        {
            Debug.LogWarning("缺少 BuildModeRender/ObstacleSet 的 SpriteRenderer", grid);
            return;
        }

        if (
            !AssetProvider.Instance.GetObstalceIcon(obstacle.ObstacleIcon, out Sprite sprite)
            || sprite == null
        )
        {
            Debug.LogWarning($"找不到障碍物贴图 {obstacle.ObstacleIcon}", grid);
            return;
        }

        roadPointOrder.Remove(grid);
        grid.EditorObstacleId = obstacleIdInput;
        grid.EditorBuildMark = GridItem.BuildMark.ObstacleSet;
        renderer.sprite = sprite;
        RefreshCoverage(grids, level);
    }

    private bool TryGetLevel(out cfg.LevelConfig level)
    {
        if (GameConfig.Tables.TbLevel.DataMap.TryGetValue(levelId, out level))
            return true;

        Debug.LogWarning($"找不到关卡配置 {levelId}");
        return false;
    }

    private static void RefreshCoverage(GridItem[] grids, cfg.LevelConfig level)
    {
        var gridsByIndex = grids.ToDictionary(grid => grid.GridIndex);
        int columns = level.LevelMapEditorData.GridColums;
        int rows = level.LevelMapEditorData.GridRows;

        foreach (GridItem grid in grids)
        {
            if (grid.EditorBuildMark == GridItem.BuildMark.Affected)
                grid.EditorBuildMark = default;
        }

        foreach (GridItem grid in grids)
        {
            if (
                grid.EditorBuildMark != GridItem.BuildMark.ObstacleSet
                || !grid.EditorObstacleId.HasValue
                || !GameConfig.Tables.TbObstacle.DataMap.TryGetValue(
                    grid.EditorObstacleId.Value,
                    out var obstacle
                )
            )
                continue;

            int row = grid.GridIndex / columns;
            int col = grid.GridIndex % columns;
            foreach (var offset in obstacle.ObstacleAffctGridsOffset)
            {
                int targetRow = row - offset.Y;
                int targetCol = col + offset.X;
                if (targetRow < 0 || targetRow >= rows || targetCol < 0 || targetCol >= columns)
                    continue;

                int index = targetRow * columns + targetCol;
                if (
                    gridsByIndex.TryGetValue(index, out var affected)
                    && affected.EditorBuildMark == GridItem.BuildMark.Buildalbe
                )
                    affected.EditorBuildMark = GridItem.BuildMark.Affected;
            }
        }

        foreach (GridItem grid in grids)
        {
            Transform renderRoot = grid.transform.Find("BuildModeRender");
            if (renderRoot == null)
                continue;

            string markName = grid.EditorBuildMark.ToString();
            foreach (Transform preview in renderRoot)
            {
                if (System.Enum.TryParse(preview.name, out GridItem.BuildMark _))
                    preview.gameObject.SetActive(preview.name == markName);
            }
        }
    }

    private static void DrawExport(string label, string value)
    {
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        EditorGUILayout.SelectableLabel(value, EditorStyles.textField, GUILayout.Height(18));
        if (GUILayout.Button($"复制{label}"))
            EditorGUIUtility.systemCopyBuffer = value;
    }
}
