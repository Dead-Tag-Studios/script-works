using UnityEngine;

namespace DeadTag.ScriptWorks
{
    public static class BehaviourExtensions
    {
		// Container helpers

		public static void SetContainer(this Behaviour behaviour, string containerName) => behaviour.transform.SetContainer(containerName);
		public static void SetContainer(this Transform transform, string containerName)
		{
			// Put into container
			GameObject enemiesContainer = GameObject.Find(containerName);
			if (enemiesContainer == null) enemiesContainer = new GameObject(containerName);
			transform.SetParent(enemiesContainer.transform, true);
		}

		// Search helpers
		
		public static BehaviourType GetClosest<BehaviourType>(this Behaviour behaviour, BehaviourType[] otherBehaviours) where BehaviourType : MonoBehaviour => behaviour.transform.GetClosest(otherBehaviours);
		public static BehaviourType GetClosest<BehaviourType>(this Transform transform, BehaviourType[] otherBehaviours) where BehaviourType : MonoBehaviour
		{
			BehaviourType closestBehaviour = null;
			float closestDistance = float.MaxValue;

			foreach (BehaviourType behaviour in otherBehaviours)
			{
				float distance = Vector3.Distance(transform.position, behaviour.transform.position);
				if (distance < closestDistance)
				{
					closestBehaviour = behaviour;
					closestDistance = distance;
				}
			}

			return closestBehaviour;
		}
    }
}
