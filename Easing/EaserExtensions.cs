using System;
using System.Threading;
using UnityEngine;

namespace DeadTag.ScriptWorks
{
	public static class EaserExtensions
	{
		// Generic ease method without easer
		public static async Awaitable AutoEase<FieldOwner, Field>(
			this FieldOwner fieldOwner, Field from, Field to, float seconds,
			EaseFunctions.Ease<FieldOwner, Field> easeFunction, SetFunctions.Set<FieldOwner, Field> setFunction
		)
		{
			Easer easer = new(seconds);
			await fieldOwner.AutoEase(easer, from, to, easeFunction, setFunction);
		}
		
		// Generic ease method with easer
		public static async Awaitable AutoEase<FieldOwner, Field>(
			this FieldOwner fieldOwner, Easer easer, Field from, Field to,
			EaseFunctions.Ease<FieldOwner, Field> easeFunction, SetFunctions.Set<FieldOwner, Field> setFunction
		)
		{
			while (easer.IsEasing)
			{
				easeFunction(easer, fieldOwner, from, to);
				await Awaitable.NextFrameAsync();
			}
			setFunction(fieldOwner, to);
		}

		// Transform Position
		
		public static async Awaitable AutoEasePosition(this Transform transform, Vector3 from, Vector3 to, float seconds)
		{
			Easer easer = new(seconds);
			await transform.AutoEasePosition(easer, from, to);
		}
		
		public static async Awaitable AutoEasePosition(this Transform transform, Easer easer, Vector3 from, Vector3 to)
		{
			await transform.AutoEase(easer, from, to, EaseFunctions.TransformPosition, SetFunctions.TransformPosition);
		}
		
		// Transform Rotation

		public static async Awaitable AutoEaseRotation(this Transform transform, Quaternion from, Quaternion to,
			float seconds)
		{
			Easer easer = new(seconds);
			await transform.AutoEaseRotation(easer, from, to);
		}
		
		public static async Awaitable AutoEaseRotation(this Transform transform, Easer easer, Quaternion from, Quaternion to)
		{
			await transform.AutoEase(easer, from, to, EaseFunctions.TransformRotation, SetFunctions.TransformRotation);
		}
		
		// Rigidbody Position
		
		public static async Awaitable AutoEasePosition(this Rigidbody rigidbody, Vector3 from, Vector3 to, float seconds)
		{
			Easer easer = new(seconds);
			await rigidbody.AutoEasePosition(easer, from, to);
		}
		
		public static async Awaitable AutoEasePosition(this Rigidbody rigidbody, Easer easer, Vector3 from, Vector3 to)
		{
			await rigidbody.AutoEase(easer, from, to, EaseFunctions.RigidbodyPosition, SetFunctions.RigidbodyPosition);
		}
		
		// Transform Rotation
		
		public static async Awaitable AutoEaseRotation(this Rigidbody rigidbody, Quaternion from, Quaternion to,
			float seconds)
		{
			Easer easer = new(seconds);
			await rigidbody.AutoEaseRotation(easer, from, to);
		}
		
		public static async Awaitable AutoEaseRotation(this Rigidbody rigidbody, Easer easer, Quaternion from, Quaternion to)
		{
			await rigidbody.AutoEase(easer, from, to, EaseFunctions.RigidbodyRotation, SetFunctions.RigidbodyRotation);
		}
	}
}