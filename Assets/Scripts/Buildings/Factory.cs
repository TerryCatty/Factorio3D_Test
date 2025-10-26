using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Factory : Building
{
    [SerializeField] protected float timeMake;
    [SerializeField] protected float countPerTime;
    [SerializeField] protected ReceipeInfo receip;

    private float timer;

    public override void Init()
    {
        base.Init();

        timer = timeMake;
    }

    public override void AddItem(ItemInfo item)
    {
       base.AddItem(item);
    }


    private void Update()
    {
        if (isActive == false) return;

        if (timer > 0) timer -= GlobalTime.deltaTime;
        else
        {
            timer = timeMake;
            ActionOnTime();
        }
    }

    protected virtual void ActionOnTime()
    {
        for (int i = 0; i < countPerTime; i++)
        {
            if (CanCraft() == false) return;

            Craft();
        }
    }

    public override void ReplaceStorage()
    {
         
    }

    public bool CanCraft()
    {
        int itemCountHave = 0;

        foreach(var item in receip.itemsToCraft)
        {
           foreach(var storageItem in enterStorage)
            {
                if(storageItem.item == item.item)
                {
                    if (item.count <= storageItem.count) itemCountHave++;
                    else return false;
                }
            }
        }

        return itemCountHave == receip.itemsToCraft.Count;
    }

    public virtual void Craft()
    {
        List<ItemStorage> binStorage = new List<ItemStorage>();

        foreach (var item in receip.itemsToCraft)
        {
            foreach (var storageItem in enterStorage)
            {
                if (storageItem.item == item.item)
                {
                    storageItem.count -= item.count;
                    if(storageItem.count == 0) binStorage.Add(storageItem);
                }
            }
        }

        AddCraftedItem(receip.itemOutput);

        enterStorage = enterStorage.Except(binStorage).ToList();
    }

    public void AddCraftedItem(ItemInfo item)
    {
        foreach(var craftedItemStor in outerStorage)
        {
            if(craftedItemStor.item == item)
            {
                craftedItemStor.count++;
                return;
            }
        }

        ItemStorage craftedItem = new ItemStorage();
        craftedItem.count = 1;
        craftedItem.item = item;

        outerStorage.Add(craftedItem);
    }

}

[System.Serializable]
public class ItemStorage
{
    public ItemInfo item;
    public int count;
}