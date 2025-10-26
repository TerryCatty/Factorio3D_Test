using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "Receipe")]
public class ReceipeInfo : ScriptableObject
{
    public List<CraftItemInfo> itemsToCraft;
    public ItemInfo itemOutput;
}

[System.Serializable]
public struct CraftItemInfo
{
    public ItemInfo item;
    public int count;
}
