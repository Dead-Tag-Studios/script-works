using System;
using UnityEngine;
using UnityEngine.Animations;

namespace ScriptWorks
{
	public static class ClassExtensions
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

		// World position
		
		public static Vector3 GetPosition(this MonoBehaviour monoBehaviour) => monoBehaviour.transform.position;
		public static void SetPosition(this MonoBehaviour monoBehaviour, Vector3 position) => monoBehaviour.transform.position = position;
		public static Vector3 GetLocalPosition(this MonoBehaviour monoBehaviour) => monoBehaviour.transform.localPosition;
		public static void SetLocalPosition(this MonoBehaviour monoBehaviour, Vector3 position) => monoBehaviour.transform.localPosition = position;
		
		// World rotation
		
		public static Quaternion Rotation(this MonoBehaviour monoBehaviour) => monoBehaviour.transform.rotation;
		public static void SetRotation(this MonoBehaviour monoBehaviour, Quaternion rotation) =>
			monoBehaviour.transform.rotation = rotation;
		public static Quaternion LocalRotation(this MonoBehaviour monoBehaviour) => monoBehaviour.transform.localRotation;
		public static void SetLocalRotation(this MonoBehaviour monoBehaviour, Quaternion rotation) =>
			monoBehaviour.transform.localRotation = rotation;
		
		// Mono behaviours

		public static void SetContainer(this Behaviour behaviour, string containerName) =>
			behaviour.transform.SetContainer(containerName);
		public static void SetContainer(this Transform transform, string containerName)
		{
			// Put into container
			GameObject enemiesContainer = GameObject.Find(containerName);
			if (enemiesContainer == null) enemiesContainer = new GameObject(containerName);
			transform.SetParent(enemiesContainer.transform, true);
		}

		public static BehaviourType GetClosest<BehaviourType>(this Behaviour behaviour, BehaviourType[] otherBehaviours) where BehaviourType : MonoBehaviour
			=> behaviour.transform.GetClosest(otherBehaviours);
		
		public static BehaviourType GetClosest<BehaviourType>(this Transform transform, BehaviourType[] otherBehaviours) where BehaviourType : MonoBehaviour
		{
			BehaviourType closestBehaviour = null;
			float closestDistance = float.MaxValue;

			foreach (BehaviourType behaviour in otherBehaviours)
			{
				float distance = Vector3.Distance(transform.position, behaviour.GetPosition());
				if (distance < closestDistance)
				{
					closestBehaviour = behaviour;
					closestDistance = distance;
				}
			}

			return closestBehaviour;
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
