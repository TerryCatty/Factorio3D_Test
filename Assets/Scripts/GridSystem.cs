using UnityEngine;

public class GridSystem : MonoBehaviour
{
    [SerializeField] private Vector2 tileSize;
    [SerializeField] private Vector2Int gridSize;
    [SerializeField] private Transform startGridPoint;
    [SerializeField] private Color gridColor;

    private CellInfo[,] cellsList;
    private Building[,] buildingsList;

    public static GridSystem instance;
    private void Awake()
    {
        instance = this;

        cellsList = new CellInfo[gridSize.x, gridSize.y];
        buildingsList = new Building[gridSize.x, gridSize.y];

        for(int i = 0; i < cellsList.GetLength(0); i++)
        {
            for(int j = 0; j < cellsList.GetLength(1); j++)
            {
                cellsList[i, j] = new CellInfo();

                float posX = i * tileSize.x - tileSize.x / 2;
                float posZ = j * tileSize.y - tileSize.y / 2;

                cellsList[i, j].position = new Vector3(startGridPoint.position.x + posX, 0, startGridPoint.position.z + posZ);
            }
        }
    }

    public Vector2Int GetPositionCell(Vector3 mousePosition)
    {
        Vector3 startGridVector = startGridPoint.position;
        startGridVector.y = 0;

        mousePosition.y = 0;

        int cellX = mousePosition.x >= startGridPoint.position.x ?
            Mathf.Abs(Mathf.FloorToInt(startGridVector.x - mousePosition.x)) : 1;
        int cellZ = mousePosition.z >= startGridPoint.position.z ? 
            Mathf.Abs(Mathf.FloorToInt(startGridVector.z - mousePosition.z)) : 1;


        if (cellX <= 0) cellX = 1;
        if(cellX > gridSize.x) cellX = gridSize.x;

        if (cellZ <= 0) cellZ = 1;
        if (cellZ > gridSize.y) cellZ = gridSize.y;



        return new Vector2Int(cellX, cellZ);
    }

    public bool ExistCell(Vector2Int indexes)
    {
        if ((indexes.x < 0 || indexes.x  >= gridSize.x)
            || (indexes.y < 0 || indexes.y >= gridSize.y)) return false;

        return true;
    }

    public CellInfo GetInfoCell(Vector2Int indexes)
    {
        return cellsList[indexes.x, indexes.y];
    }
    public Building GetInfoBuildingCell(Vector2Int indexes)
    {
        return buildingsList[indexes.x, indexes.y];
    }

    public void PlaceBuilding(BuildingInfo info, Building building, Vector2Int indexes)
    {
        cellsList[indexes.x, indexes.y]._Taked = true;
        buildingsList[indexes.x, indexes.y] = building;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = gridColor;

        Vector3 startPosRay = startGridPoint.position;

        float lineX = tileSize.x * gridSize.x;
        float lineZ = tileSize.y * gridSize.y;

        for (int i = 0; i < gridSize.x + 1; i++)
        {
            Gizmos.DrawRay(startPosRay, startGridPoint.forward * lineX);

            startPosRay.x += tileSize.x;
        }

        startPosRay = startGridPoint.position;
        for (int i = 0; i < gridSize.y + 1; i++)
        {
            Gizmos.DrawRay(startPosRay, startGridPoint.right * lineZ);
            startPosRay.z += tileSize.y;
        }
    }
}


[System.Serializable]
public struct CellInfo
{
    public Vector3 position;
    public bool _Taked;
}