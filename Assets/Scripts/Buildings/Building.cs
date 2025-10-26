using System.Collections.Generic;
using UnityEngine;

public class Building : MonoBehaviour
{
    [SerializeField] protected BuildingInfo buildingInfo;
    [SerializeField] protected List<Building> buildingsNear;
    [SerializeField] protected Vector2Int indexCurrentCell;
    [SerializeField] protected Transform outputPos;
    [SerializeField] protected List<ItemStorage> enterStorage;
    [SerializeField] protected List<ItemStorage> outerStorage;
    public bool isActive;
    public virtual void Init()
    {
        CheckBuildings.instance.onCheckEvent += Action;

        isActive = true;

        NearBuildingsNotify();
    }

    public virtual void NearBuildingsNotify()
    {
        List<Vector2Int> listNearPos = new List<Vector2Int>();

        listNearPos.Add(new Vector2Int(0, 1) + indexCurrentCell);
        listNearPos.Add(new Vector2Int(0, -1)  + indexCurrentCell);
        listNearPos.Add(new Vector2Int(1, 0) + indexCurrentCell);
        listNearPos.Add(new Vector2Int(-1, 0) + indexCurrentCell);

        foreach(Vector2Int pos in listNearPos)
        {
            if (GridSystem.instance.ExistCell(pos))
            {
                if (GridSystem.instance.GetInfoCell(pos)._Taked)
                {
                    Building building = GridSystem.instance.GetInfoBuildingCell(pos);
                    building.AddNearBuilding(this);
                    AddNearBuilding(building);
                }
            }
        }
    }

    public virtual void AddItem(ItemInfo item)
    {
        foreach (var storageItem in enterStorage)
        {
            if (storageItem.item == item)
            {
                storageItem.count++;
                return;
            }
        }

        ItemStorage newStorage = new ItemStorage();
        newStorage.item = item;
        newStorage.count = 1;

        enterStorage.Add(newStorage);
    }

    public void SetBuildingInfo(BuildingInfo buildingInfo)
    {
        this.buildingInfo = buildingInfo;
    }
    public void SetCellIndex(Vector2Int cellIndex)
    {
        indexCurrentCell = cellIndex;
    }
    protected virtual void Action()
    {
        if (isActive == false) return;

        Vector2Int newPos = GridSystem.instance.GetPositionCell(outputPos.position);

        if (GridSystem.instance.ExistCell(newPos))
        {
            if (GridSystem.instance.GetInfoCell(newPos)._Taked)
            {
                Building building = GridSystem.instance.GetInfoBuildingCell(newPos);

                foreach(var storageItem in outerStorage)
                {
                    for(int i = 0; i < storageItem.count; i++)
                    {
                        building.AddItem(storageItem.item);
                    }
                }

                building.ReplaceStorage();
            }
        }

        outerStorage.Clear();
    }

    public void AddNearBuilding(Building building)
    {
        if (building == null || buildingsNear.Contains(building)) return;

        buildingsNear.Add(building);
    }

    public virtual void ReplaceStorage()
    {
        outerStorage = enterStorage;
    }

    public void RemoveNearBuilding(Building building)
    {
        if (building == null || buildingsNear.Contains(building) == false) return;

        buildingsNear.Remove(building);
    }

    private void OnDestroy()
    {
        CheckBuildings.instance.onCheckEvent -= Action;
    }
}
