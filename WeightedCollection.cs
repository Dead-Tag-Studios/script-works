using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	[Serializable]
	public class WeightedCollection<ItemType> : IEnumerable<ItemType>
	{
		// General
		[SerializeField] private List<WeightedItem<ItemType>> items = new();
		private Seed seed;

		// Interface
		public int Count => items.Count;
		private Seed Seed => seed ??= new Seed();
		public IReadOnlyList<WeightedItem<ItemType>> Items => items;

		public WeightedCollection()
		{
			seed = new Seed();
		}

		public WeightedCollection(Seed seed)
		{
			this.seed = seed;
		}

		public void Add(ItemType item, float weight)
		{
			WeightedItem<ItemType> weightedItem = new(item, weight);
			items.Add(weightedItem);
		}

		public ItemType PopRandom()
		{
			// Get item
			int itemIndex = GetRandomIndex();
			WeightedItem<ItemType> weightedItem = items[itemIndex];

			// Pop item
			items.RemoveAt(itemIndex);
			return weightedItem.Item;
		}

		public ItemType GetRandom()
		{
			int itemIndex = GetRandomIndex();
			return items[itemIndex].Item;
		}

		public float GetTotalWeight() => items.Sum(item => item.Weight);

		public int GetRandomIndex()
		{
			// Get random position
			float totalWeight = GetTotalWeight();
			float weightedPosition = Seed.NextFloat(0, totalWeight);
			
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