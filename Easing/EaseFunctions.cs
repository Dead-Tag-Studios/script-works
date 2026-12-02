using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public static class EaseFunctions
	{
		public delegate void Ease<FieldOwner, Field>(Easer easer, FieldOwner fieldOwner, Field from, Field to);
		
		public static void TransformPosition(Easer easer, Transform transform, Vector3 from, Vector3 to)
		{
			transform.position = easer.EaseVector(from, to);
		}

		public static void TransformRotation(Easer easer, Transform transform, Quaternion from, Quaternion to)
		{
			transform.rotation = easer.EaseQuaternion(from, to);
		}

		public static void RigidbodyPosition(Easer easer, Rigidbody rigidbody, Vector3 from, Vector3 to)
		{
			rigidbody.MovePosition(easer.EaseVector(from, to));
		}

		public static void RigidbodyRotation(Easer easer, Rigidbody rigidbody, Quaternion from, Quaternion to)
		{
			rigidbody.MoveRotation(easer.EaseQuaternion(from, to));
		}
	}
}