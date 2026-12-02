using System;

namespace DeadTag.ScriptWorks
{
    [Serializable]
    public class WeightedItem<ItemType>
    {
        public ItemType Item;
        public float Weight;
        
        public WeightedItem(ItemType item, float weight)
        {
            Item = item;
            Weight = weight;
        }
    }
}