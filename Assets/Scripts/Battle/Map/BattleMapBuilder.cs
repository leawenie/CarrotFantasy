using UnityEngine;

public class BattleMapBuilder
{
    private const float gridXOffset = 0.8f;
    private const float gridYOffset = 0.8f;

    private System.Collections.Generic.List<GameObject> gridList = new();

    private Vector3 GetStartGridPos(float mapWidth, float mapHeight, int gridColums, int gridRows)
    {
        float cellWidth = mapWidth / gridColums;
        float cellHeight = mapHeight / gridRows;

        float startX = -mapWidth / 2f + cellWidth / 2f;
        float startY = mapHeight / 2f - cellHeight / 2f;

        return new Vector3(startX, startY, 0);
    }

    public void CreateMap(int levelId)
    {
        //设置地图和路背景
        Sprite mapBackground = AssetProvider.Instance.spriteMap[levelId][0];
        Sprite roadBackground = AssetProvider.Instance.spriteMap[levelId][1];

        AssetProvider.Instance.MapBackground.sprite = mapBackground;
        AssetProvider.Instance.RoadBackground.sprite = roadBackground;

        cfg.LevelConfig config = GameConfig.Tables.TbLevel.Get(levelId);
        var mapData = config.LevelMapEditorData;
        int gridColumns = mapData.GridColums;
        int gridRows = mapData.GridRows;

        Vector3 startPos = GetStartGridPos(
            mapData.LevelMapWidth,
            mapData.LevelMapHeight,
            gridColumns,
            gridRows
        );

        GridManager gridManager = GridManager.Instance;
        gridManager.ClearGrids();

        // 第一遍：创建并登记所有配置过的格子。
        for (int row = 0; row < gridRows; row++)
        {
            for (int col = 0; col < gridColumns; col++)
            {
                int index = row * gridColumns + col;
                if (!mapData.GridsMarkMap.TryGetValue(index, out cfg.GridMark gridMark))
                    continue;

                Vector3 gridPos = new Vector3(
                    startPos.x + col * gridXOffset,
                    startPos.y - row * gridYOffset,
                    0f
                );

                gridManager.CreateGrid(index, gridMark, gridPos);
            }
        }

        // 第二遍：所有格子登记后，再放置障碍物并登记占用。
        foreach (var entry in mapData.ObstacleSetMap)
        {
            int gridIndex = entry.Key;
            int obstacleId = entry.Value;
            GridItem grid = gridManager.GetGridByIndex(gridIndex);

            if (grid == null || grid.GridMark != cfg.GridMark.ObstacleSet)
            {
                throw new System.InvalidOperationException(
                    $"关卡 {levelId} 的障碍物 {obstacleId} 配置在无效的中心格 {gridIndex}。"
                );
            }

            gridManager.PutObstacleInGrid(gridIndex, obstacleId);
        }

        HandleRoadPath(levelId);
    }

    private void HandleRoadPath(int levelId)
    {
        cfg.LevelConfig config = GameConfig.Tables.TbLevel.Get(levelId);
        int pathStartIndex = config.LevelMapEditorData.RoadPath[0];
        int pathEndIndex = config.LevelMapEditorData.RoadPath[
            config.LevelMapEditorData.RoadPath.Count - 1
        ];

        roadStart = GameObject.Instantiate(
            AssetProvider.Instance.RoadPathStartPrefab,
            AssetProvider.Instance.PathRoot,
            false
        );

        GridItem startPathGrid = GridManager.Instance.GetGridByIndex(pathStartIndex);
        roadStart.transform.position = startPathGrid.gameObject.transform.position;
    }

    private GameObject roadStart;

    public void EndBattle()
    {
        if (roadStart != null)
            Object.Destroy(roadStart);
        roadStart = null;
    }

    private bool TryGetObstacleId(cfg.LevelConfig config, int gridIndex, out int obstacleId)
    {
        return config.LevelMapEditorData.ObstacleSetMap.TryGetValue(gridIndex, out obstacleId);
    }
}
