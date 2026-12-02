using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public class Seed
	{
		private System.Random random;

		public Seed()
		{
			random = new();
		}

		public Seed(int seed)
		{
			random = new(seed);
		}

		public int Value
		{
			set => random = new(value);
		}

		public int NextInteger() => random.Next();
		public int NextInteger(int max) => random.Next(max);
		public int NextInteger(int minInclusive, int maxExclusive) => random.Next(minInclusive, maxExclusive);

		public float NextFloat() => (float)random.NextDouble();

		public float NextFloat(float max)
		{
			return NextFloat() * max;
		}

		public float NextFloat(float min, float max)
		{
			return min + NextFloat() * (max - min);
		}

		public double NextDouble()
		{
			return random.NextDouble();
		}

		public bool NextBool()
		{
			return NextBool(0.5f);
		}

		public bool NextBool(float trueChance)
		{
			return NextDouble() < trueChance;
		}

		public float NextRadians()
		{
			return NextFloat() * MathF.PI * 2f;
		}

		public float NextDegrees()
		{
			return NextFloat() * 360f;
		}

		public Vector2 NextUnitVector2()
		{
			float radians = NextRadians();
			float x = MathF.Cos(radians);
			float y = MathF.Sin(radians);
			return new Vector2(x, y);
		}

		public Vector2 NextVector2(float westX, float southY, float eastX, float northY)
		{
			float x = NextFloat(westX, eastX);
			float y = NextFloat(southY, northY);
			return new Vector2(x, y);
		}

		public Vector2Int NextVector2Int(int westXInclusive, int southYInclusive, int eastXExclusive, int northYExclusive)
		{
			int x = NextInteger(westXInclusive, eastXExclusive);
			int y = NextInteger(southYInclusive, northYExclusive);
			return new Vector2Int(x, y);
		}

		public Vector3 NextUnitVector3()
		{
			float azimuth = NextRadians();
			float z = NextFloat(-1f, 1f);
			float radius = MathF.Sqrt(1f - z * z);

			float x = radius * MathF.Cos(azimuth);
			float y = radius * MathF.Sin(azimuth);
			return new Vector3(x, y, z);
		}

		public void ShuffleNextList<Type>(IList<Type> list)
		{
			for (int index = list.Count - 1; index > 0; index--)
			{
				int randomIndex = NextInteger(index + 1);
				(list[index], list[randomIndex]) = (list[randomIndex], list[index]);
			}
		}

		public List<Type> GetNextShuffledList<Type>(IList<Type> list)
		{
			List<Type> shuffledList = new(list);
			ShuffleNextList(shuffledList);
			return shuffledList;
		}

		public int NextIndex<Type>(ICollection<Type> collection)
		{
			return NextInteger(collection.Count);
		}

		public Type NextItem<Type>(IList<Type> list)
		{
			int randomIndex = NextIndex(list);
			return list[randomIndex];
		}

		public Type RemoveNextItem<Type>(IList<Type> list)
		{
			int index = NextIndex(list);
			Type item = list[index];
			list.RemoveAt(index);
			return item;
		}
	}
}