using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public static class SetFunctions
	{
		public delegate void Set<FieldOwner, Field>(FieldOwner fieldOwner, Field value);
		
		public static void TransformPosition(Transform transform, Vector3 position)
		{
			transform.position = position;
		}

		public static void TransformRotation(Transform transform, Quaternion rotation)
		{
			transform.rotation = rotation;
		}
		
		public static void RigidbodyPosition(Rigidbody rigidbody, Vector3 position)
		{
			rigidbody.MovePosition(position);
		}

		public static void RigidbodyRotation(Rigidbody rigidbody, Quaternion rotation)
		{
			rigidbody.MoveRotation(rotation);
		}
	}
}