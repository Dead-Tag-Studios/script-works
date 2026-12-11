using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	[Serializable]
	public class WeightedCollection<ItemType> : IEnumerable<ItemType>, ISerializationCallbackReceiver
	{
		// General
		[SerializeField] private List<WeightedItem<ItemType>> items = new();
		private Seed seed;

		// Interface
		public int Count => items.Count;
		public float TotalWeight { get; private set; }
		private Seed Seed => seed ??= new Seed();
		public List<WeightedItem<ItemType>> Items => items;

		public WeightedCollection()
		{
			seed = new Seed();
		}

		public WeightedCollection(Seed seed)
		{
			this.seed = seed;
		}

		public void OnAfterDeserialize()
		{
			TotalWeight = 0;
			foreach (WeightedItem<ItemType> weightedItem in items)
				TotalWeight += weightedItem.Weight;
		}

		public void OnBeforeSerialize() { }

		public void Add(ItemType item, float weight)
		{
			WeightedItem<ItemType> weightedItem = new(item, weight);
			TotalWeight += weight;
			items.Add(weightedItem);
		}

		public ItemType PopRandom()
		{
			// Get item
			int itemIndex = GetRandomIndex();
			WeightedItem<ItemType> weightedItem = items[itemIndex];

			// Pop item
			TotalWeight -= weightedItem.Weight;
			items.RemoveAt(itemIndex);
			return weightedItem.Item;
		}

		public ItemType GetRandom()
		{
			int itemIndex = GetRandomIndex();
			return items[itemIndex].Item;
		}

		public int GetRandomIndex()
		{
			// Get random position
			float weightedPosition = Seed.NextFloat(0, TotalWeight);
			
			// Initialize loop
			int itemIndex;
			float currentPosition = 0;
			
			// Loop until position is found
			for (itemIndex = 0; itemIndex < items.Count; itemIndex++)
			{
				WeightedItem<ItemType> weightedItem = items[itemIndex];
				currentPosition += weightedItem.Weight;
				if (currentPosition > weightedPosition) break;
			}

			return itemIndex;
		}

		public WeightedCollection<ItemType> Copy()
		{
			return Copy(seed);
		}
		
		public WeightedCollection<ItemType> Copy(Seed seed)
		{
			WeightedCollection<ItemType> copy = new(seed);
			foreach (WeightedItem<ItemType> weightedItem in items) copy.Add(weightedItem.Item, weightedItem.Weight);
			return copy;
		}

		public IEnumerator<ItemType> GetEnumerator()
		{
			foreach (WeightedItem<ItemType> weightedItem in items) yield return weightedItem.Item;
		}
		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

		public IEnumerable IterateAndPop()
		{
			while (Count > 0) yield return PopRandom();
		}
	}
}