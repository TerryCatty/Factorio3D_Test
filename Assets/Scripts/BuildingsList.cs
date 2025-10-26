using UnityEngine;
using System.Collections.Generic;

public class BuildingsList : MonoBehaviour
{
    [SerializeField] private List<BuildingInfo> infos;

    public static BuildingsList instance;

    private void Awake()
    {
        instance = this;
    }

    public BuildingInfo GetInfo(int index)
    {
        if(index < 0 || index >= infos.Count) return null;

        return infos[index];
    }
}
