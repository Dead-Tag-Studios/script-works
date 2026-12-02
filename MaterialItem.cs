using System;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	[Serializable]
	public struct MaterialItem
	{
		public string Alias;
		public Renderer Renderer;
		public Material Material;
		public int SlotIndex;

		public void Apply()
		{
			Renderer.ApplyMaterial(Material, SlotIndex);
		}
	}
}