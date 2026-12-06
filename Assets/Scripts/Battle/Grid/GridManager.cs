using UnityEngine;

public class GridManager
{
    private static GridManager _instance;
    public static GridManager Instance
    {
        get
        {
            if (_instance == null)
                _instance = new GridManager();
            return _instance;
        }
    }

    private System.Collections.Generic.Dictionary<int, GridItem> grids = new();
    public GridItem InteractionFocusGrid { get; private set; }

    public void CreateGrid(int gridIndex, cfg.GridMark gridMark, Vector3 gridPos)
    {
        GameObject grid = AssetProvider.Instance.Pool.Get(AssetProvider.Instance.GridPrefab);
        grid.transform.SetParent(AssetProvider.Instance.GridRoot);

        grid.transform.position = gridPos;
        grid.name = $"grid_{gridIndex}";

        GridItem gridItem = grid.GetComponent<GridItem>();

        gridItem.Init(gridIndex, gridMark);
        grid.SetActive(true);
        gridItem.StartHighLight();

        grids.Add(gridIndex, gridItem);
    }

    public GridItem GetGridByIndex(int index)
    {
        if (!grids.TryGetValue(index, out GridItem grid))
            return null;
        return grid;
    }

    public void ClearGrids()
    {
        foreach (GridItem gridItem in grids.Values)
        {
            if (gridItem == null)
                continue;

            gridItem.Rest();
            AssetProvider.Instance.Pool.Release(gridItem.gameObject);
        }
        grids.Clear();
    }

    public void SetInteractionFocusGrid(int gridIndex)
    {
        if (!grids.TryGetValue(gridIndex, out GridItem gridItem))
        {
            InteractionFocusGrid = null;
        }
        else
        {
            InteractionFocusGrid = gridItem;
        }
    }

    #region 障碍物部分

    public void PutObstacleInGrid(int gridIndex, int obstacleId)
    {
        if (!grids.TryGetValue(gridIndex, out GridItem gridItem))
            throw new System.InvalidOperationException($"Id为{gridIndex}的格子不存在");
        if (gridItem.HasObstacle)
            return;
        gridItem.AddObstacle(obstacleId);
    }

    #endregion

    #region 炮台部分
    public void BuildTurretInGrid(int turretId)
    {
        if (InteractionFocusGrid == null)
            throw new System.InvalidOperationException($"当前未选择格子");
        if (InteractionFocusGrid.HasTurret)
            return;
        //Todo 金币验证
        InteractionFocusGrid.AddTurret(turretId);
    }

    public void UpgradeTurret()
    {
        if (InteractionFocusGrid == null)
            throw new System.InvalidOperationException($"当前未选择格子");
        if (!InteractionFocusGrid.HasTurret)
            return;
        //Todo 金币验证

        InteractionFocusGrid.UpgradeTurret();
    }

    public void DemolishTurret()
    {
        if (InteractionFocusGrid == null)
            throw new System.InvalidOperationException($"当前未选择格子");
        if (!InteractionFocusGrid.HasTurret)
            return;
        InteractionFocusGrid.DemolishTurret();
    }

    #endregion
}
