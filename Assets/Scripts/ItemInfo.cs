using UnityEngine;

[CreateAssetMenu(fileName = "Item")]
public class ItemInfo : ScriptableObject
{
    public string id;
    public GameObject prefab;
    public int countTakeCells;
}
