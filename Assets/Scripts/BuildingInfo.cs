using UnityEngine;

[CreateAssetMenu(fileName = "BuildingInfo")]
public class BuildingInfo : ScriptableObject
{
    public string id;
    public Building prefab;
}
