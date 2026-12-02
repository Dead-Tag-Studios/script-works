using System;
using UnityEngine;
using UnityEngine.Animations;

namespace DeadTag.ScriptWorks
{
	public static class MiscellaneousExtensions
	{
		// Colors
		
		public static Color SetAlpha(this Color color, float alpha)
		{
			color.a = alpha;
			return color;
		}

		public static string ToHex(this Color color) => "#" + ColorUtility.ToHtmlStringRGBA(color);

		public static Color ToColor(this string hexString)
		{
			bool didSucceed = ColorUtility.TryParseHtmlString(hexString, out Color color);
			if (!didSucceed) throw new InvalidCastException();
			return color;
		}
		
		// Constraints

		public static void ClearSources(this ParentConstraint constraint)
		{
			while (constraint.sourceCount > 0) constraint.RemoveSource(0);
		}

		public static void CreateAndAddSource(this ParentConstraint constraint, Transform sourceTransform)
		{
			ConstraintSource constraintSource = new()
			{
				sourceTransform = sourceTransform,
				weight = 1f
			};
			constraint.AddSource(constraintSource);
		}
		
		// Materials

		public static void ApplyMaterial(this Renderer renderer, Material material) => renderer.ApplyMaterial(material, 0);
		public static void ApplyMaterial(this Renderer renderer, Material material, int materialSlot)
		{
			Material[] materials = renderer.materials;
			materials[materialSlot] = material;
			renderer.materials = materials;
		}
	}
}
