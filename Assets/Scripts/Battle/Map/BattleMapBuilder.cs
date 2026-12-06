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
        cfg.LevelConfig config = GameConfig.Tables.TbLevel.Get(levelId);
        float mapWidth = config.LevelMapEditorData.LevelMapWidth;
        float mapHeight = config.LevelMapEditorData.LevelMapHeight;
        int gridColums = config.LevelMapEditorData.GridColums;
        int gridRows = config.LevelMapEditorData.GridRows;

        Vector3 startPos = GetStartGridPos(mapWidth, mapHeight, gridColums, gridRows);
        GridManager.Instance.ClearGrids();

        for (int row = 0; row < gridRows; row++)
        {
            for (int col = 0; col < gridColums; col++)
            {
                int index = row * gridColums + col;
                float xOffset = col * gridXOffset + startPos.x;
                float yOffset = startPos.y - row * gridYOffset;
                if (
                    !config.LevelMapEditorData.GridsMarkMap.TryGetValue(
                        index,
                        out cfg.GridMark gridMark
                    )
                )
                    continue;

                Vector3 gridPos = new Vector3(xOffset, yOffset, 0);

                GridManager.Instance.CreateGrid(index, gridMark, gridPos);

                switch (gridMark)
                {
                    case cfg.GridMark.ObstacleSet:
                        bool suc = TryGetObstacleId(config, index, out int obstacleId);
                        if (!suc)
                            throw new System.InvalidOperationException(
                                $"不存在Id为{obstacleId}的障碍物"
                            );
                        GridManager.Instance.PutObstacleInGrid(index, obstacleId);
                        break;
                    default:
                        break;
                }
            }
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

        GameObject roadStart = GameObject.Instantiate(
            AssetProvider.Instance.RoadPathStartPrefab,
            AssetProvider.Instance.PathRoot,
            false
        );

        GridItem startPathGrid = GridManager.Instance.GetGridByIndex(pathStartIndex);
        roadStart.transform.position = startPathGrid.gameObject.transform.position;

        GameObject roadEnd = GameObject.Instantiate(
            AssetProvider.Instance.CarrotPrefab,
            AssetProvider.Instance.PathRoot,
            false
        );

        GridItem endPathGrid = GridManager.Instance.GetGridByIndex(pathEndIndex);
        Debug.Log("", endPathGrid);
        roadEnd.transform.position = endPathGrid.gameObject.transform.position;
    }

    private bool TryGetObstacleId(cfg.LevelConfig config, int gridIndex, out int obstacleId)
    {
        return config.LevelMapEditorData.ObstacleSetMap.TryGetValue(gridIndex, out obstacleId);
    }
}
